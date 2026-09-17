using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace Game.SaveSystem;

public interface ISaveParticipant
{
    string Id { get; }
    IReadOnlySet<string> Dependencies { get; }
    IReadOnlyDictionary<string, object?> Capture();
    void Restore(IReadOnlyDictionary<string, object?> data);
    IReadOnlyList<string> Validate(IReadOnlyDictionary<string, object?> data) => Array.Empty<string>();
}

public interface ISaveSettingsStore
{
    void SaveSettings();
    void LoadSettings();
    void ResetGameProgressOnly();
}

public interface ISaveCodec
{
    byte[] Encode(SaveData save);
    SaveData Decode(byte[] bytes);
}

public interface ISaveMigration
{
    int FromVersion { get; }
    int ToVersion { get; }
    SaveData Migrate(SaveData save);
}

public sealed record SaveMetadata(string SlotId, string SaveType, long TimestampEpochMs, long PlayTimeMs = 0, string DisplayName = "");
public sealed record SaveData(int SaveVersion, SaveMetadata Metadata,
    IReadOnlyDictionary<string, object?> Player,
    IReadOnlyDictionary<string, object?> World,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, object?>> Modules,
    string Checksum = "");
public sealed record SaveSettings(int MaxSlots = 10, int BackupCount = 2, bool AutosaveEnabled = true, long AutosaveCooldownMs = 30_000);
public enum SaveType { Manual, Autosave, Quicksave }

public sealed class SaveSystem
{
    private readonly DirectoryInfo _root;
    private readonly ISaveCodec _codec;
    private readonly SaveSettings _settings;
    private readonly int _currentVersion;
    private readonly Dictionary<int, ISaveMigration> _migrations;
    private readonly Dictionary<string, ISaveParticipant> _participants = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, object> _locks = new(StringComparer.Ordinal);
    private long _lastAutosaveAt;

    public SaveSystem(string root, ISaveCodec codec, int currentVersion, SaveSettings? settings = null, IEnumerable<ISaveMigration>? migrations = null)
    {
        _root = new DirectoryInfo(root);
        _codec = codec ?? throw new ArgumentNullException(nameof(codec));
        _settings = settings ?? new SaveSettings();
        _currentVersion = currentVersion;
        if (_settings.MaxSlots <= 0 || _settings.BackupCount < 0 || _settings.AutosaveCooldownMs < 0 || currentVersion <= 0)
            throw new ArgumentOutOfRangeException(nameof(settings), "Invalid save settings or version.");
        _migrations = (migrations ?? Array.Empty<ISaveMigration>()).ToDictionary(m => m.FromVersion);
        if (_migrations.Count != (migrations ?? Array.Empty<ISaveMigration>()).Count()) throw new ArgumentException("Duplicate migration source version.", nameof(migrations));
        if (_migrations.Values.Any(m => m.ToVersion <= m.FromVersion)) throw new ArgumentException("Invalid migration chain.", nameof(migrations));
        _root.Create();
    }

    public void Register(ISaveParticipant participant)
    {
        ArgumentNullException.ThrowIfNull(participant);
        if (string.IsNullOrWhiteSpace(participant.Id)) throw new ArgumentException("Save participant id must not be blank.");
        lock (_participants)
        {
            if (!_participants.TryAdd(participant.Id, participant)) throw new InvalidOperationException($"Duplicate Save participant: {participant.Id}");
        }
    }

    public void Create(string slotId, SaveType type = SaveType.Manual, string displayName = "", long playTimeMs = 0)
    {
        ValidateSlot(slotId);
        if (playTimeMs < 0) throw new ArgumentOutOfRangeException(nameof(playTimeMs));
        var gate = _locks.GetOrAdd(slotId, _ => new object());
        lock (gate)
        {
            if (type == SaveType.Autosave)
            {
                if (!_settings.AutosaveEnabled || !CanAutosave()) return;
            }
            if (!SlotFile(slotId).Exists) EnsureSlotCapacity();
            var save = Capture(slotId, type, displayName, playTimeMs);
            WriteAtomic(slotId, save);
            if (type == SaveType.Autosave) Interlocked.Exchange(ref _lastAutosaveAt, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        }
    }

    public void RequestAutosave(string slotId, string reason, long playTimeMs = 0) => Create(slotId, SaveType.Autosave, $"Autosave: {(reason ?? string.Empty)[..Math.Min(120, (reason ?? string.Empty).Length)]}", playTimeMs);
    public void Overwrite(string slotId, long playTimeMs = 0) => Create(slotId, SaveType.Manual, playTimeMs: playTimeMs);
    public void QuickSave(string slotId, long playTimeMs = 0) => Create(slotId, SaveType.Quicksave, playTimeMs: playTimeMs);

    public SaveData Load(string slotId)
    {
        ValidateSlot(slotId);
        var gate = _locks.GetOrAdd(slotId, _ => new object());
        lock (gate)
        {
            var candidates = new List<FileInfo> { SlotFile(slotId) };
            candidates.AddRange(Enumerable.Range(1, _settings.BackupCount).Select(i => BackupFile(slotId, i)));
            candidates = candidates.Where(f => f.Exists).ToList();
            if (candidates.Count == 0) throw new FileNotFoundException($"Save slot '{slotId}' does not exist.");
            Exception? last = null;
            foreach (var file in candidates)
            {
                try { return ValidateAndMigrate(_codec.Decode(File.ReadAllBytes(file.FullName)), slotId); }
                catch (Exception ex) when (ex is not StackOverflowException and not OutOfMemoryException) { last = ex; }
            }
            throw new InvalidDataException($"Save slot '{slotId}' is corrupted and no valid backup is available.", last);
        }
    }

    public void Restore(string slotId)
    {
        var save = Load(slotId);
        foreach (var participant in DependencyOrder())
        {
            var data = participant.Id switch { "World" => save.World, "Characters" => save.Player, _ => save.Modules.TryGetValue(participant.Id, out var value) ? value : new Dictionary<string, object?>() };
            var errors = participant.Validate(data);
            if (errors.Count != 0) throw new InvalidDataException($"{participant.Id}: {string.Join(", ", errors)}");
            participant.Restore(data);
        }
    }

    public void Delete(string slotId)
    {
        ValidateSlot(slotId);
        var gate = _locks.GetOrAdd(slotId, _ => new object());
        lock (gate)
        {
            SlotFile(slotId).Delete();
            for (var i = 1; i <= _settings.BackupCount; i++) BackupFile(slotId, i).Delete();
            TempFile(slotId).Delete();
        }
    }

    private SaveData Capture(string slotId, SaveType type, string displayName, long playTimeMs)
    {
        IReadOnlyDictionary<string, object?> player = new Dictionary<string, object?>();
        IReadOnlyDictionary<string, object?> world = new Dictionary<string, object?>();
        var modules = new Dictionary<string, IReadOnlyDictionary<string, object?>>(StringComparer.Ordinal);
        foreach (var p in DependencyOrder())
        {
            var data = p.Capture();
            var errors = p.Validate(data);
            if (errors.Count != 0) throw new InvalidDataException($"{p.Id} validation failed: {string.Join(", ", errors)}");
            if (p.Id == "Characters") player = data; else if (p.Id == "World") world = data; else modules[p.Id] = data;
        }
        return WithChecksum(new SaveData(_currentVersion, new SaveMetadata(slotId, type.ToString().ToUpperInvariant(), DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), playTimeMs, displayName), player, world, modules));
    }

    private SaveData ValidateAndMigrate(SaveData original, string expectedSlotId)
    {
        if (!string.Equals(original.Metadata.SlotId, expectedSlotId, StringComparison.Ordinal)) throw new InvalidDataException("Save slot metadata mismatch");
        if (original.SaveVersion <= 0 || original.Metadata.TimestampEpochMs <= 0 || original.Metadata.PlayTimeMs < 0) throw new InvalidDataException("Invalid save metadata");
        if (!Enum.TryParse<SaveType>(original.Metadata.SaveType, true, out _)) throw new InvalidDataException("Invalid save type");
        if (!string.Equals(original.Checksum, ComputeChecksum(original), StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Checksum mismatch");
        var save = original;
        var seen = new HashSet<int>();
        while (save.SaveVersion < _currentVersion)
        {
            if (!seen.Add(save.SaveVersion) || !_migrations.TryGetValue(save.SaveVersion, out var migration)) throw new InvalidDataException($"No valid migration from SaveVersion {save.SaveVersion}");
            var migrated = migration.Migrate(save);
            if (migrated.SaveVersion != migration.ToVersion) throw new InvalidDataException("Migration returned an unexpected version");
            save = migrated with { Checksum = "" };
        }
        if (save.SaveVersion != _currentVersion) throw new InvalidDataException($"Unsupported SaveVersion {save.SaveVersion}");
        save = WithChecksum(save);
        ValidatePayload(save);
        return save;
    }

    private void ValidatePayload(SaveData save)
    {
        lock (_participants)
        {
            var errors = _participants.Values.SelectMany(p =>
            {
                var data = p.Id switch { "World" => save.World, "Characters" => save.Player, _ => save.Modules.TryGetValue(p.Id, out var value) ? value : new Dictionary<string, object?>() };
                return p.Validate(data).Select(e => $"{p.Id}: {e}");
            }).ToArray();
            if (errors.Length != 0) throw new InvalidDataException(string.Join("; ", errors));
        }
        if (!string.Equals(save.Checksum, ComputeChecksum(save), StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Checksum mismatch");
    }

    private SaveData WithChecksum(SaveData save) => save with { Checksum = ComputeChecksum(save) };
    private string ComputeChecksum(SaveData save) => Convert.ToHexString(SHA256.HashData(_codec.Encode(save with { Checksum = "" }))).ToLowerInvariant();

    private void WriteAtomic(string slotId, SaveData save)
    {
        _root.Create();
        var target = SlotFile(slotId); var temp = TempFile(slotId);
        File.WriteAllBytes(temp.FullName, _codec.Encode(save));
        var roundTrip = _codec.Decode(File.ReadAllBytes(temp.FullName));
        if (!string.Equals(roundTrip.Checksum, save.Checksum, StringComparison.OrdinalIgnoreCase) || !string.Equals(roundTrip.Checksum, ComputeChecksum(roundTrip), StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Temporary save validation failed");
        if (target.Exists && _settings.BackupCount > 0) RotateBackups(slotId);
        try { File.Move(temp.FullName, target.FullName, true); }
        catch { temp.Refresh(); if (temp.Exists) File.Copy(temp.FullName, target.FullName, true); temp.Delete(); }
    }

    private void RotateBackups(string slotId)
    {
        for (var i = _settings.BackupCount; i >= 2; i--)
        {
            var from = BackupFile(slotId, i - 1); var to = BackupFile(slotId, i);
            if (from.Exists) File.Move(from.FullName, to.FullName, true);
        }
        var primary = SlotFile(slotId); if (primary.Exists) File.Copy(primary.FullName, BackupFile(slotId, 1).FullName, true);
    }

    private IReadOnlyList<ISaveParticipant> DependencyOrder()
    {
        List<ISaveParticipant> all; lock (_participants) all = _participants.Values.ToList();
        var byId = all.ToDictionary(p => p.Id, StringComparer.Ordinal); var result = new List<ISaveParticipant>(); var visiting = new HashSet<string>(); var visited = new HashSet<string>();
        void Visit(string id)
        {
            if (visited.Contains(id)) return;
            if (!visiting.Add(id)) throw new InvalidOperationException($"Save dependency cycle involving {id}");
            if (!byId.TryGetValue(id, out var p)) throw new InvalidOperationException($"Missing Save participant dependency: {id}");
            foreach (var dep in p.Dependencies.OrderBy(x => x, StringComparer.Ordinal)) Visit(dep);
            visiting.Remove(id); visited.Add(id); result.Add(p);
        }
        foreach (var p in all.OrderBy(p => p.Id, StringComparer.Ordinal)) Visit(p.Id);
        return result;
    }

    private void EnsureSlotCapacity()
    {
        var count = _root.EnumerateFiles("*.save", SearchOption.TopDirectoryOnly).Count();
        if (count >= _settings.MaxSlots) throw new InvalidOperationException($"Maximum save slots reached: {_settings.MaxSlots}");
    }

    private bool CanAutosave() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - Interlocked.Read(ref _lastAutosaveAt) >= _settings.AutosaveCooldownMs;
    private static void ValidateSlot(string id) { if (string.IsNullOrWhiteSpace(id) || id.Length > 64 || id.Any(c => !(char.IsLetterOrDigit(c) || c is '_' or '-'))) throw new ArgumentException("Invalid slot id", nameof(id)); }
    private FileInfo SlotFile(string id) => new(Path.Combine(_root.FullName, id + ".save"));
    private FileInfo TempFile(string id) => new(Path.Combine(_root.FullName, id + ".save.tmp"));
    private FileInfo BackupFile(string id, int n) => new(Path.Combine(_root.FullName, $"{id}.save.bak{n}"));
}
