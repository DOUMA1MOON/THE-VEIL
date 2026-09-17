using global::Android.Content;
using System.Text.Json;
using GameHost.Runtime;

namespace ToaGame.GameHost.Android;

internal sealed record GameSceneSaveState(
    GameSessionMode Mode, float X, float Y, float Z, float Yaw, float Pitch,
    int Ammo, bool TargetDefeated,
    int StoryChapter = 1,
    IReadOnlyList<string>? StoryFlags = null,
    string CurrentObjective = "Investigate the target site",
    int QuestProgress = 0,
    bool QuestTracked = true,
    string SelectedInventoryItem = "Standard field kit",
    bool ScannerUsed = false,
    int PlayerHealth = 100,
    float Stamina = 100f,
    string MapWaypoint = "Evidence site",
    float MapZoom = 1f);

/// <summary>Durable, versioned Story and Free World checkpoints stored in Android app-private storage.</summary>
internal sealed class AndroidSessionSave
{
    private const string Prefs = "the_veil_host_save_v2";
    private const string StoryKey = "story_json";
    private const string FreeKey = "free_json";
    private readonly ISharedPreferences _prefs;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false };

    public AndroidSessionSave(Context context)
    {
        _prefs = context.GetSharedPreferences(Prefs, FileCreationMode.Private)!;
        MigrateV1(context);
    }

    private void MigrateV1(Context context)
    {
        if (HasStorySave) return;
        var old = context.GetSharedPreferences("the_veil_host_save_v1", FileCreationMode.Private);
        if (old?.Contains("x") != true) return;
        var state = new GameSceneSaveState(
            GameSessionMode.Continue,
            old.GetFloat("x", 0), old.GetFloat("y", 1.75f), old.GetFloat("z", 0),
            old.GetFloat("yaw", 0), old.GetFloat("pitch", 0), old.GetInt("ammo", 12),
            old.GetBoolean("target_defeated", false));
        SaveStory(state);
    }

    public bool HasStorySave => _prefs.Contains(StoryKey);
    public bool HasFreeWorldSave => _prefs.Contains(FreeKey);

    public GameSceneSaveState? LoadStory() => Load(StoryKey);
    public GameSceneSaveState? LoadFreeWorld() => Load(FreeKey);
    public GameSceneSaveState? Load() => LoadStory();

    public void Save(GameSceneSaveState state)
    {
        var key = state.Mode == GameSessionMode.FreeWorld ? FreeKey : StoryKey;
        Save(key, state with { Mode = state.Mode == GameSessionMode.FreeWorld ? GameSessionMode.FreeWorld : GameSessionMode.Continue });
    }

    public void SaveStory(GameSceneSaveState state) => Save(StoryKey, state with { Mode = GameSessionMode.Continue });
    public void SaveFreeWorld(GameSceneSaveState state) => Save(FreeKey, state with { Mode = GameSessionMode.FreeWorld });

    private void Save(string key, GameSceneSaveState state)
    {
        var json = JsonSerializer.Serialize(state, JsonOptions);
        _prefs.Edit()!.PutString(key, json)!.PutLong(key + "_saved_at", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())!.Apply();
    }

    private GameSceneSaveState? Load(string key)
    {
        var json = _prefs.GetString(key, null);
        if (string.IsNullOrWhiteSpace(json)) return null;
        try { return JsonSerializer.Deserialize<GameSceneSaveState>(json, JsonOptions); }
        catch { _prefs.Edit()!.Remove(key)!.Apply(); return null; }
    }

    public void Clear() => ClearStory();
    public void ClearStory() => _prefs.Edit()!.Remove(StoryKey)!.Remove(StoryKey + "_saved_at")!.Apply();
    public void ClearFreeWorld() => _prefs.Edit()!.Remove(FreeKey)!.Remove(FreeKey + "_saved_at")!.Apply();
}
