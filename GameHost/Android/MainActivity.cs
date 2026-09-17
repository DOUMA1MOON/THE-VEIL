using global::Android.App;
using global::Android.Content;
using global::Android.OS;
using GameHost.Runtime;
using GameHost.Input;

namespace ToaGame.GameHost.Android;

[Activity(
    Label = "THE VEIL",
    MainLauncher = true,
    Exported = true,
    ScreenOrientation = global::Android.Content.PM.ScreenOrientation.Landscape,
    ConfigurationChanges =
        global::Android.Content.PM.ConfigChanges.Orientation |
        global::Android.Content.PM.ConfigChanges.ScreenSize |
        global::Android.Content.PM.ConfigChanges.ScreenLayout |
        global::Android.Content.PM.ConfigChanges.UiMode)]
public sealed class MainActivity : Activity
{
    private GameHostRuntime? _runtime;
    private CancellationTokenSource? _lifetime;
    private StartupSequenceView? _startup;
    private GameSessionState? _sessionState;
    private GameHostCommandRouter? _commands;
    private MobileControlsView? _mobileControls;
    private GameSceneView? _scene;
    private AndroidAudioPlayer? _audio;
    private AndroidSessionSave? _save;
    private global::Android.Widget.FrameLayout? _gameRoot;
    private global::Android.Widget.TextView? _systemOverlay;
    private string _selectedInventoryItem = "Standard field kit";
    private bool _scannerUsed;
    private bool _questTracked = true;
    private float _mapZoom = 1f;
    private string _mapWaypoint = "Evidence site";
    private int _questProgress = 0;
    private string _language = "ru";
    private float _musicVolume = 1f, _sfxVolume = 1f, _voiceVolume = 1f;
    private readonly StoryRuntimeState _story = new();

    protected override async void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        _lifetime = new CancellationTokenSource();

        try
        {
            _runtime = DefaultGameHostComposition.Create().CreateRuntime();
            _audio = new AndroidAudioPlayer(this, Assets!);
            _save = new AndroidSessionSave(this);
            await _runtime.StartAsync(_lifetime.Token);

            var localization = HostLocalization.Load(Assets!);
            var settingsPrefs = GetSharedPreferences("the_veil_settings_v1", FileCreationMode.Private)!;
            _language = settingsPrefs.GetString("language", Java.Util.Locale.Default?.Language ?? "ru") ?? "ru";
            if (_language is not ("ru" or "uz" or "en")) _language = "ru";
            _audio.SetLanguage(_language);
            _sessionState = new GameSessionState();
            _commands = new GameHostCommandRouter(_sessionState, _runtime.Services.Modes);
            _sessionState.ModeChanged += OnModeChanged;
            _sessionState.ExitRequestedChanged += OnExitRequested;
            _startup = new StartupSequenceView(this, localization, _commands);
            var root = _startup.CreateRoot();

            await _startup.ShowImageAsync(
                root, Resource.Drawable.toa_corp_logo_reference, 2400, _lifetime.Token);
            await _startup.ShowImageAsync(
                root, Resource.Drawable.the_veil_icon, 2200, _lifetime.Token);
            await _startup.ShowMottoAsync(root, 3000, _lifetime.Token);
            _startup.ShowMainMenu(root);
            _audio.Play("Audio/Assets/menu_chime.wav");
        }
        catch (global::System.OperationCanceledException) when (_lifetime?.IsCancellationRequested == true)
        {
        }
        catch (Exception ex)
        {
            if (_startup is not null)
                _startup.ShowError(_startup.CreateRoot(), ex);
        }
    }

    private void OnModeChanged(GameSessionMode mode)
    {
        // The host now records real menu navigation instead of silently doing nothing.
        // A future engine adapter consumes these states without changing the UI contract.
        if (mode is GameSessionMode.NewGame or GameSessionMode.Continue or GameSessionMode.FreeWorld)
        {
            var input = _runtime?.Services.Input ?? new MobileInputRouter();
            // New Game always creates a fresh renderer/state. The old scene is detached first so
            // no in-memory position, ammo, target state or camera can leak into the new session.
            if (mode == GameSessionMode.NewGame)
            {
                _save?.ClearStory();
                _scannerUsed = false; _questTracked = true; _selectedInventoryItem = "Standard field kit"; _mapWaypoint = "Evidence site"; _mapZoom = 1f;
                DestroyGameScene();
            }
            else if (_scene is not null)
            {
                DestroyGameScene();
            }

            var initial = mode == GameSessionMode.Continue ? _save?.LoadStory() : mode == GameSessionMode.FreeWorld ? _save?.LoadFreeWorld() : null;
            if (initial is not null) { _scannerUsed = initial.ScannerUsed; _questTracked = initial.QuestTracked; _selectedInventoryItem = initial.SelectedInventoryItem; _mapWaypoint = initial.MapWaypoint; _mapZoom = Math.Clamp(initial.MapZoom, .5f, 3f); _questProgress = Math.Clamp(initial.QuestProgress, 0, 100); _story.Restore(initial.StoryChapter, initial.StoryFlags, initial.QuestProgress, initial.CurrentObjective); } else if (mode == GameSessionMode.NewGame) { _story.Reset(); }
            _scene = new GameSceneView(this, input, initial);
            _scene.GameplayEvent += OnGameplayEvent;
            _scene.SaveStateChanged += OnSaveStateChanged;
            _scene.Mode = mode;
            _mobileControls ??= new MobileControlsView(this, input, HostLocalization.Load(Assets!));
            var root = new global::Android.Widget.FrameLayout(this);
            _gameRoot = root;
            root.AddView(_scene, new global::Android.Widget.FrameLayout.LayoutParams(-1, -1));
            root.AddView(_mobileControls.CreateOverlay(), new global::Android.Widget.FrameLayout.LayoutParams(-1, -1));
            _systemOverlay = new global::Android.Widget.TextView(this) { TextSize = 18 };
            _systemOverlay.SetTextColor(global::Android.Graphics.Color.White);
            _systemOverlay.SetPadding(32, 24, 32, 24);
            _systemOverlay.SetBackgroundColor(global::Android.Graphics.Color.Argb(190, 10, 14, 22));
            _systemOverlay.Visibility = global::Android.Views.ViewStates.Gone;
            var overlayLp = new global::Android.Widget.FrameLayout.LayoutParams(-1, -2) { Gravity = global::Android.Views.GravityFlags.Center };
            root.AddView(_systemOverlay, overlayLp);
            SetContentView(root);
        }
    }


    private void DestroyGameScene()
    {
        if (_scene is null) return;
        _scene.GameplayEvent -= OnGameplayEvent;
        _scene.SaveStateChanged -= OnSaveStateChanged;
        if (_gameRoot is not null)
            _gameRoot.RemoveView(_scene);
        _scene.OnPause();
        _scene = null;
    }

    private void OnSaveStateChanged(GameSceneSaveState state)
    {
        // Continue is the Story Mode checkpoint. Free World is intentionally independent and never
        // overwrites the player's story progress.
        if (state.Mode == GameSessionMode.NewGame || state.Mode == GameSessionMode.Continue)
                _save?.SaveStory(state with { Mode = GameSessionMode.Continue, SelectedInventoryItem = _selectedInventoryItem, ScannerUsed = _scannerUsed, QuestTracked = _questTracked, MapWaypoint = _mapWaypoint, MapZoom = _mapZoom });
            else if (state.Mode == GameSessionMode.FreeWorld)
                _save?.SaveFreeWorld(state with { SelectedInventoryItem = _selectedInventoryItem, ScannerUsed = _scannerUsed, QuestTracked = _questTracked, MapWaypoint = _mapWaypoint, MapZoom = _mapZoom });
    }

    public override void OnBackPressed()
    {
        if (_scene is not null)
        {
            _scene.SaveNow();
            DestroyGameScene();
            _systemOverlay = null;
            _gameRoot = null;
            if (_startup is not null)
            {
                var root = _startup.CreateRoot();
                _startup.ShowMainMenu(root);
            }
            return;
        }
        base.OnBackPressed();
    }

    protected override void OnPause()
    {
        // Persist immediately when Android backgrounds the game, not only on the 5-second autosave tick.
        _scene?.SaveNow();
        base.OnPause();
    }

    private void OnGameplayEvent(string action)
    {
        if (_scene?.Mode != GameSessionMode.FreeWorld) { _story.Handle(action); _questProgress = Math.Max(_questProgress, _story.QuestProgress); }
        if (_audio is null) return;
        switch (action)
        {
            case "attack": _audio.Play("Audio/Assets/attack.wav"); break;
            case "reload": _audio.Play("Audio/Assets/reload.wav"); break;
            case "jump": _audio.Play("Audio/Assets/jump.wav"); break;
            case "combat_hit": _audio.Play("Audio/Assets/attack.wav"); ShowSystemOverlay("HIT\nTarget damaged"); break;
            case "combat_defeated": ShowSystemOverlay("TARGET DEFEATED\nCombat encounter complete"); break;
            case "empty_magazine": ShowSystemOverlay("NO AMMO\nReload required"); break;
            case "footstep": _audio.Play("Audio/Assets/footstep.wav"); break;
            case "interact": ShowSystemOverlay("INTERACTION\nObject interaction event"); break;
            case "nexus": _audio.PlayLocalizedVoice("nexus"); break;
            case "toa_reveal": _audio.PlayLocalizedVoice("toa_reveal"); break;
            case "inventory": ShowInventoryPanel(); break;
            case "quests": ShowQuestPanel(); break;
            case "map": ShowMapPanel(); break;
            case "pause_on": ShowSystemOverlay("PAUSED\nPress Pause to continue"); break;
            case "pause_off": HideSystemOverlay(); break;
        }
    }

    private void ShowSystemOverlay(string text)
    {
        if (_systemOverlay is null) return;
        RunOnUiThread(() =>
        {
            _systemOverlay.Text = text;
            _systemOverlay.Visibility = global::Android.Views.ViewStates.Visible;
            if (text is not "PAUSED\nPress Pause to continue")
                _systemOverlay.PostDelayed(() => _systemOverlay.Visibility = global::Android.Views.ViewStates.Gone, 1800);
        });
    }

    private void ShowInventoryPanel()
    {
        if (_gameRoot is null) return;
        RunOnUiThread(() =>
        {
            var panel = CreatePanelShell("INVENTORY");
            var status = new global::Android.Widget.TextView(this) { Text = InventoryStatusText(), TextSize = 17 };
            status.SetTextColor(global::Android.Graphics.Color.LightGray);
            panel.AddView(status);

            var selectWeapon = new global::Android.Widget.Button(this) { Text = "EQUIP • FIELD WEAPON" };
            selectWeapon.Click += (_, _) => { _selectedInventoryItem = "Field weapon"; _scene?.SaveNow(); status.Text = InventoryStatusText(); };
            panel.AddView(selectWeapon);

            var scanner = new global::Android.Widget.Button(this) { Text = _scannerUsed ? "SCANNER • USED" : "USE • INVESTIGATION SCANNER" };
            scanner.Click += (_, _) =>
            {
                _scannerUsed = true;
                _questProgress = Math.Max(_questProgress, 20);
                _scene?.SaveNow();
                status.Text = InventoryStatusText();
                scanner.Text = "SCANNER • USED";
                ShowSystemOverlay("SCANNER\nEvidence scan completed");
            };
            panel.AddView(scanner);

            var reload = new global::Android.Widget.Button(this) { Text = "RELOAD WEAPON" };
            reload.Click += (_, _) =>
            {
                if (_scene?.Mode == GameSessionMode.FreeWorld)
                {
                    ShowSystemOverlay("FREE WORLD\nCombat equipment is inactive");
                    return;
                }
                _scene?.ReloadFromUI();
                status.Text = InventoryStatusText();
                ShowSystemOverlay("WEAPON\nMagazine reloaded");
            };
            panel.AddView(reload);

            AddCloseButton(panel);
            AddPanel(panel);
        });
    }

    private string InventoryStatusText()
    {
        var ammo = _scene?.CurrentAmmo ?? 12;
        var defeated = _scene?.TargetDefeated == true ? "YES" : "NO";
        var evidence = _scannerUsed ? "1 scan" : "0 scans";
        return $"EQUIPPED\n• {_selectedInventoryItem}\n\nWEAPON\n• Magazine: {ammo} / 12\n\nINVESTIGATION\n• Scanner: {(_scannerUsed ? "ready / used" : "ready")}\n• Evidence scans: {evidence}\n\nTARGET DEFEATED: {defeated}";
    }

    private void ShowQuestPanel()
    {
        if (_gameRoot is null) return;
        RunOnUiThread(() =>
        {
            var panel = CreatePanelShell("QUESTS");
            var status = new global::Android.Widget.TextView(this) { Text = QuestStatusText(), TextSize = 17 };
            status.SetTextColor(global::Android.Graphics.Color.LightGray);
            panel.AddView(status);

            var track = new global::Android.Widget.Button(this) { Text = _questTracked ? "UNTRACK OBJECTIVE" : "TRACK OBJECTIVE" };
            track.Click += (_, _) =>
            {
                _questTracked = !_questTracked;
                _scene?.SaveNow();
                track.Text = _questTracked ? "UNTRACK OBJECTIVE" : "TRACK OBJECTIVE";
                status.Text = QuestStatusText();
            };
            panel.AddView(track);

            var investigate = new global::Android.Widget.Button(this) { Text = "INVESTIGATE CURRENT OBJECTIVE" };
            investigate.Click += (_, _) =>
            {
                _scene?.RequestInteraction();
                status.Text = QuestStatusText();
                ShowSystemOverlay("QUEST\nInvestigation interaction triggered");
            };
            panel.AddView(investigate);

            var refresh = new global::Android.Widget.Button(this) { Text = "REFRESH PROGRESS" };
            refresh.Click += (_, _) => status.Text = QuestStatusText();
            panel.AddView(refresh);

            AddCloseButton(panel);
            AddPanel(panel);
        });
    }

    private string QuestStatusText()
    {
        var defeated = _scene?.TargetDefeated == true;
        if (defeated) _questProgress = Math.Max(_questProgress, 80);
        else _questProgress = Math.Clamp(_questProgress, 0, 79);
        var objective = _story.Objective;
        var progress = $"{_questProgress}%";
        return $"MAIN INVESTIGATION\n\nOBJECTIVE\n{objective}\n\nPROGRESS\n{progress}\n\nTRACKING\n{(_questTracked ? "ACTIVE" : "OFF")}";
    }

    private void ShowMapPanel()
    {
        if (_gameRoot is null) return;
        RunOnUiThread(() =>
        {
            var panel = CreatePanelShell("MAP");
            var status = new global::Android.Widget.TextView(this) { Text = MapStatusText(), TextSize = 17 };
            status.SetTextColor(global::Android.Graphics.Color.LightGray);
            panel.AddView(status);
            var map = new WorldMapView(this);
            map.LayoutParameters = new global::Android.Widget.LinearLayout.LayoutParams(-1, 420);
            map.Configure(() => (_scene?.PlayerX ?? 0f, _scene?.PlayerZ ?? 0f), () => _mapWaypoint, _mapZoom);
            panel.AddView(map);

            var waypoint = new global::Android.Widget.Button(this) { Text = "SET WAYPOINT • EVIDENCE SITE" };
            waypoint.Click += (_, _) => { _mapWaypoint = "Evidence site"; map.Invalidate(); status.Text = MapStatusText(); _scene?.SaveNow(); };
            panel.AddView(waypoint);

            var nexus = new global::Android.Widget.Button(this) { Text = "SET WAYPOINT • NEXUS SECTOR" };
            nexus.Click += (_, _) => { _mapWaypoint = "Nexus sector"; map.Invalidate(); status.Text = MapStatusText(); _scene?.SaveNow(); };
            panel.AddView(nexus);

            var toa = new global::Android.Widget.Button(this) { Text = "SET WAYPOINT • TOA SECTOR" };
            toa.Click += (_, _) => { _mapWaypoint = "TOA sector"; map.Invalidate(); status.Text = MapStatusText(); _scene?.SaveNow(); };
            panel.AddView(toa);

            var zoomIn = new global::Android.Widget.Button(this) { Text = "MAP ZOOM +" };
            zoomIn.Click += (_, _) => { _mapZoom = Math.Min(3f, _mapZoom + .25f); map.SetZoom(_mapZoom); status.Text = MapStatusText(); _scene?.SaveNow(); };
            panel.AddView(zoomIn);
            var zoomOut = new global::Android.Widget.Button(this) { Text = "MAP ZOOM −" };
            zoomOut.Click += (_, _) => { _mapZoom = Math.Max(.5f, _mapZoom - .25f); map.SetZoom(_mapZoom); status.Text = MapStatusText(); _scene?.SaveNow(); };
            panel.AddView(zoomOut);

            AddCloseButton(panel);
            AddPanel(panel);
        });
    }

    private string MapStatusText()
    {
        var x = _scene?.PlayerX ?? 0f; var z = _scene?.PlayerZ ?? 0f;
        return $"OPEN WORLD MAP\n\n┌───────────────┐\n│  TOA SECTOR   │\n│       •       │\n│   ────┼────   │\n│       ▲       │\n│  NEXUS SECTOR │\n└───────────────┘\n\nPLAYER\nX {x:0.0} / Z {z:0.0}\n\nWAYPOINT\n{_mapWaypoint}\nZOOM\n{_mapZoom:0.00}x";
    }

    private global::Android.Widget.LinearLayout CreatePanelShell(string title)
    {
        var panel = new global::Android.Widget.LinearLayout(this) { Orientation = global::Android.Widget.Orientation.Vertical };
        panel.SetPadding(44, 32, 44, 32);
        panel.SetBackgroundColor(global::Android.Graphics.Color.Argb(245, 8, 14, 24));
        var heading = new global::Android.Widget.TextView(this) { Text = title, TextSize = 25 };
        heading.SetTextColor(global::Android.Graphics.Color.White);
        panel.AddView(heading);
        return panel;
    }

    private void AddCloseButton(global::Android.Widget.LinearLayout panel)
    {
        var close = new global::Android.Widget.Button(this) { Text = "CLOSE" };
        close.Click += (_, _) => _gameRoot?.RemoveView(panel);
        panel.AddView(close);
    }

    private void AddPanel(global::Android.Widget.LinearLayout panel)
    {
        if (_gameRoot is null) return;
        var lp = new global::Android.Widget.FrameLayout.LayoutParams(-1, -2) { Gravity = global::Android.Views.GravityFlags.Center };
        _gameRoot.AddView(panel, lp);
    }

    private void ShowPanel(string title, string body)
    {
        if (_gameRoot is null) return;
        RunOnUiThread(() =>
        {
            var panel = CreatePanelShell(title);
            var content = new global::Android.Widget.TextView(this) { Text = body, TextSize = 17 };
            content.SetTextColor(global::Android.Graphics.Color.LightGray);
            content.SetPadding(0, 18, 0, 18);
            panel.AddView(content);
            AddCloseButton(panel);
            AddPanel(panel);
        });
    }

    private void HideSystemOverlay()
    {
        if (_systemOverlay is null) return;
        RunOnUiThread(() => _systemOverlay.Visibility = global::Android.Views.ViewStates.Gone);
    }

    private void OnExitRequested()
    {
        if (!IsFinishing)
            FinishAndRemoveTask();
    }

    protected override async void OnDestroy()
    {
        _lifetime?.Cancel();
        _lifetime?.Dispose();
        _lifetime = null;

        if (_runtime is not null)
        {
            try
            {
                await _runtime.StopAsync();
            }
            catch (global::System.OperationCanceledException)
            {
            }
        }

        if (_sessionState is not null)
            _sessionState.ModeChanged -= OnModeChanged;
        _sessionState = null;
        _commands = null;
        _audio?.Dispose();
        _audio = null;
        DestroyGameScene();
        _save = null;
        _runtime = null;
        base.OnDestroy();
    }
}
