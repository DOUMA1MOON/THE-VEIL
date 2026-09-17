namespace Game.SaveSystem.Tests;

public static class SaveSystemTests
{
    public static void Run()
    {
        var root = Path.Combine(Path.GetTempPath(), "game-save-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var codec = new JsonSaveCodec();
            var system = new SaveSystem(root, codec, 1, new SaveSettings(10, 2, true, 0));
            system.Register(new TestParticipant("World"));
            system.Register(new TestParticipant("Characters", ["World"]));
            system.Create("slot1");
            var loaded = system.Load("slot1");
            if (loaded.SaveVersion != 1 || loaded.Metadata.SlotId != "slot1") throw new Exception("Save round-trip failed.");
            system.QuickSave("slot1");
            system.Delete("slot1");
            try { system.Load("slot1"); throw new Exception("Delete failed."); } catch (FileNotFoundException) { }
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private sealed class TestParticipant(string id, IEnumerable<string>? deps = null) : SaveParticipantBase(id, deps)
    {
        public override IReadOnlyDictionary<string, object?> Capture() => new Dictionary<string, object?> { ["ok"] = true };
        public override void Restore(IReadOnlyDictionary<string, object?> data) { }
    }
}
