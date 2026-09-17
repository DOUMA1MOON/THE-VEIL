using global::Android.App;
using global::Android.Content;
using global::Android.Graphics;
using global::Android.Views;
using global::Android.Widget;
using GameHost.Runtime;

namespace ToaGame.GameHost.Android;

internal sealed class StartupSequenceView
{
    private readonly Activity _activity;
    private readonly HostLocalization _localization;
    private readonly GameHostCommandRouter _commands;
    private bool _inputLocked;

    public StartupSequenceView(Activity activity, HostLocalization localization, GameHostCommandRouter commands)
    {
        _activity = activity ?? throw new ArgumentNullException(nameof(activity));
        _localization = localization ?? throw new ArgumentNullException(nameof(localization));
        _commands = commands ?? throw new ArgumentNullException(nameof(commands));
    }

    public LinearLayout CreateRoot()
    {
        var root = new LinearLayout(_activity) { Orientation = Orientation.Vertical };
        root.SetGravity(GravityFlags.Center);
        root.SetPadding(32, 32, 32, 32);
        root.SetBackgroundColor(Color.Black);
        _activity.SetContentView(root);
        return root;
    }

    public async Task ShowImageAsync(LinearLayout root, int resourceId, int durationMs, CancellationToken cancellationToken)
    {
        _inputLocked = true;
        root.RemoveAllViews();
        var image = new ImageView(_activity);
        image.SetImageResource(resourceId);
        image.SetAdjustViewBounds(true);
        image.SetScaleType(ImageView.ScaleType.CenterInside);
        root.AddView(image, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
        await Task.Delay(durationMs, cancellationToken);
    }

    public async Task ShowMottoAsync(LinearLayout root, int durationMs, CancellationToken cancellationToken)
    {
        _inputLocked = true;
        root.RemoveAllViews();
        var motto = new TextView(_activity) { Text = _localization.Text("intro.motto") };
        motto.SetGravity(GravityFlags.Center);
        motto.TextSize = 24;
        motto.SetTextColor(Color.White);
        motto.SetPadding(48, 48, 48, 48);
        root.AddView(motto, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
        await Task.Delay(durationMs, cancellationToken);
    }

    public void ShowMainMenu(LinearLayout root)
    {
        _inputLocked = false;
        root.RemoveAllViews();
        AddTitle(root, "app.title");
        AddButton(root, "menu.new_game", () => ShowSessionScreen(root, GameSessionMode.NewGame));
        if (HasSave())
            AddButton(root, "menu.continue", () => ShowSessionScreen(root, GameSessionMode.Continue));
        AddButton(root, "menu.free_world", () => ShowSessionScreen(root, GameSessionMode.FreeWorld));
        AddButton(root, "menu.settings", () => ShowSessionScreen(root, GameSessionMode.Settings));
        AddButton(root, "menu.exit", _commands.Exit);
    }

    private bool HasSave() => _activity.GetSharedPreferences("the_veil_host_save_v2", FileCreationMode.Private)?.Contains("story_json") == true;

    private void ShowSessionScreen(LinearLayout root, GameSessionMode mode)
    {
        if (_inputLocked) return;
        _inputLocked = true;
        switch (mode)
        {
            case GameSessionMode.NewGame: _commands.NewGame(); break;
            case GameSessionMode.Continue: _commands.Continue(); break;
            case GameSessionMode.FreeWorld: _commands.FreeWorld(); break;
            case GameSessionMode.Settings: _commands.Settings(); break;
        }
        root.RemoveAllViews();
        AddTitle(root, mode switch
        {
            GameSessionMode.NewGame => "menu.new_game",
            GameSessionMode.Continue => "menu.continue",
            GameSessionMode.FreeWorld => "menu.free_world",
            GameSessionMode.Settings => "menu.settings",
            _ => "app.title"
        });
        var statusKey = mode switch
        {
            GameSessionMode.NewGame => "host.new_game.ready",
            GameSessionMode.Continue => "host.continue.ready",
            GameSessionMode.FreeWorld => "host.free_world.ready",
            GameSessionMode.Settings => "host.settings.ready",
            _ => "app.title"
        };
        if (mode == GameSessionMode.Settings)
        {
            AddSettingsControls(root);
        }
        else
        {
            var status = new TextView(_activity) { Text = _localization.Text(statusKey) };
            status.SetGravity(GravityFlags.Center);
            status.TextSize = 18;
            status.SetTextColor(Color.White);
            status.SetPadding(24, 24, 24, 24);
            root.AddView(status, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
        }
        AddButton(root, "menu.back", () => { _commands.BackToMainMenu(); ShowMainMenu(root); });
    }

    private void AddSettingsControls(LinearLayout root)
    {
        var prefs = _activity.GetSharedPreferences("the_veil_settings_v1", FileCreationMode.Private)!;
        var sound = new CheckBox(_activity) { Text = "Sound effects" , Checked = prefs.GetBoolean("sound", true) };
        sound.SetTextColor(Color.White);
        sound.CheckedChange += (_, e) => prefs.Edit()!.PutBoolean("sound", e.IsChecked).Apply();
        root.AddView(sound);

        var voice = new CheckBox(_activity) { Text = "Voice / dialogue" , Checked = prefs.GetBoolean("voice", true) };
        voice.SetTextColor(Color.White);
        voice.CheckedChange += (_, e) => prefs.Edit()!.PutBoolean("voice", e.IsChecked).Apply();
        root.AddView(voice);

        AddSettingsSlider(root, "Music volume", "music_volume", prefs.GetFloat("music_volume", 1f));
        AddSettingsSlider(root, "SFX volume", "sfx_volume", prefs.GetFloat("sfx_volume", 1f));
        AddSettingsSlider(root, "Voice volume", "voice_volume", prefs.GetFloat("voice_volume", 1f));

        var language = new Spinner(_activity);
        var langs = new[] { "Русский", "O'zbek", "English" };
        language.Adapter = new ArrayAdapter<string>(_activity, global::Android.Resource.Layout.SimpleSpinnerItem, langs);
        language.SetSelection(prefs.GetString("language", "ru") switch { "uz" => 1, "en" => 2, _ => 0 });
        language.ItemSelected += (_, e) => { var code = e.Position switch { 1 => "uz", 2 => "en", _ => "ru" }; prefs.Edit()!.PutString("language", code).Apply(); } ;
        root.AddView(language, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));

        var graphics = new TextView(_activity) { Text = "Graphics: adaptive resolution • OpenGL ES 2.0 • 60 FPS target", TextSize = 16 };
        graphics.SetTextColor(Color.White); graphics.SetPadding(0, 18, 0, 18); root.AddView(graphics);
        var controls = new TextView(_activity) { Text = "Controls: touch layout adapts to screen size", TextSize = 16 };
        controls.SetTextColor(Color.White); controls.SetPadding(0, 8, 0, 18); root.AddView(controls);
        AddSettingsSlider(root, "Camera sensitivity", "camera_sensitivity", prefs.GetFloat("camera_sensitivity", 2.4f), 0.5f, 5f);
        AddSettingsSlider(root, "UI scale", "ui_scale", prefs.GetFloat("ui_scale", 1f), 0.75f, 1.35f);
        var autosave = new CheckBox(_activity) { Text = "Automatic saves", Checked = prefs.GetBoolean("autosave", true) }; autosave.SetTextColor(Color.White); autosave.CheckedChange += (_, e) => prefs.Edit()!.PutBoolean("autosave", e.IsChecked).Apply(); root.AddView(autosave);
        var reduced = new CheckBox(_activity) { Text = "Reduce motion", Checked = prefs.GetBoolean("reduce_motion", false) }; reduced.SetTextColor(Color.White); reduced.CheckedChange += (_, e) => prefs.Edit()!.PutBoolean("reduce_motion", e.IsChecked).Apply(); root.AddView(reduced);
    }

    private void AddSettingsSlider(LinearLayout root, string label, string key, float value, float min = 0f, float max = 1f)
    {
        var labelView = new TextView(_activity) { Text = $"{label}: {value:0.00}", TextSize = 16 }; labelView.SetTextColor(Color.White); root.AddView(labelView);
        var bar = new SeekBar(_activity) { Max = 100, Progress = (int)Math.Clamp((value - min) / Math.Max(0.001f, max - min) * 100f, 0f, 100f) };
        bar.ProgressChanged += (_, e) => { var v = min + (max - min) * e.Progress / 100f; labelView.Text = $"{label}: {v:0.00}"; prefsForSettings().Edit()!.PutFloat(key, v).Apply(); };
        root.AddView(bar, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
        global::Android.Content.ISharedPreferences prefsForSettings() => _activity.GetSharedPreferences("the_veil_settings_v1", FileCreationMode.Private)!;
    }

    private void AddTitle(LinearLayout root, string key)
    {
        var title = new TextView(_activity) { Text = _localization.Text(key) };
        title.SetGravity(GravityFlags.Center);
        title.TextSize = 32;
        title.SetTextColor(Color.White);
        root.AddView(title);
    }

    private void AddButton(LinearLayout root, string key, Action action)
    {
        var button = new Button(_activity) { Text = _localization.Text(key) };
        button.Click += (_, _) =>
        {
            if (_inputLocked && key != "menu.back") return;
            action();
        };
        root.AddView(button);
    }

    public void ShowError(LinearLayout root, Exception ex)
    {
        _inputLocked = true;
        root.RemoveAllViews();
        var status = new TextView(_activity)
        {
            Text = $"{_localization.Text("app.title")}\n\n{ex.Message}"
        };
        status.SetGravity(GravityFlags.Center);
        status.TextSize = 18;
        status.SetTextColor(Color.White);
        root.AddView(status, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
    }
}
