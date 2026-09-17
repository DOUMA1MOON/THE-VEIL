using global::Android.Graphics;
using global::Android.Content;
using global::Android.Views;
using global::Android.Widget;
using GameHost.Input;

namespace ToaGame.GameHost.Android;

internal sealed class MobileControlsView
{
    private readonly Activity _activity;
    private readonly IMobileInputRouter _input;
    private readonly HostLocalization _localization;

    public MobileControlsView(Activity activity, IMobileInputRouter input, HostLocalization localization)
    {
        _activity = activity ?? throw new ArgumentNullException(nameof(activity));
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _localization = localization ?? throw new ArgumentNullException(nameof(localization));
    }

    public FrameLayout CreateOverlay()
    {
        var root = new FrameLayout(_activity);
        root.SetBackgroundColor(Color.Transparent);
        root.ViewTreeObserver!.GlobalLayout += (_, _) => ApplyResponsiveSizes(root);
        AddJoystick(root, MobileInputAction.Move, GravityFlags.Left | GravityFlags.Bottom, "ui.controls.movement");
        AddJoystick(root, MobileInputAction.Look, GravityFlags.Right | GravityFlags.Bottom, "ui.controls.camera");
        AddButton(root, MobileInputAction.Attack, "ui.controls.attack", GravityFlags.Right | GravityFlags.CenterVertical);
        AddButton(root, MobileInputAction.Aim, "ui.controls.aim", GravityFlags.Right | GravityFlags.CenterVertical, 220);
        AddButton(root, MobileInputAction.Reload, "ui.controls.reload", GravityFlags.Right | GravityFlags.CenterVertical, 330);
        AddButton(root, MobileInputAction.Interact, "ui.controls.interact", GravityFlags.Right | GravityFlags.CenterVertical, 440);
        AddButton(root, MobileInputAction.Jump, "ui.controls.jump", GravityFlags.Left | GravityFlags.CenterVertical, 220);
        AddButton(root, MobileInputAction.Crouch, "ui.controls.crouch", GravityFlags.Left | GravityFlags.CenterVertical, 330);
        AddButton(root, MobileInputAction.Walk, "ui.controls.walk", GravityFlags.Left | GravityFlags.CenterVertical, 440);
        AddButton(root, MobileInputAction.Sprint, "ui.controls.sprint", GravityFlags.Left | GravityFlags.CenterVertical, 550);
        AddButton(root, MobileInputAction.Inventory, "ui.controls.inventory", GravityFlags.Top | GravityFlags.Right);
        AddButton(root, MobileInputAction.QuestLog, "ui.controls.quests", GravityFlags.Top | GravityFlags.Right, 120);
        AddButton(root, MobileInputAction.Map, "ui.controls.map", GravityFlags.Top | GravityFlags.Right, 240);
        AddButton(root, MobileInputAction.Pause, "ui.controls.pause", GravityFlags.Top | GravityFlags.Right, 360);
        return root;
    }

    private void ApplyResponsiveSizes(FrameLayout root)
    {
        // All gameplay controls are sized from the current display, so portrait/tablet/different
        // landscape resolutions do not inherit the old fixed 300x300 / 150x100 layout.
        var dm = _activity.Resources?.DisplayMetrics;
        var minSide = Math.Min(dm?.WidthPixels ?? 720, dm?.HeightPixels ?? 480);
        var uiScale = Math.Clamp(_activity.GetSharedPreferences("the_veil_settings_v1", FileCreationMode.Private)?.GetFloat("ui_scale", 1f) ?? 1f, 0.75f, 1.35f);
        var buttonW = Math.Max(108, Math.Min(170, (int)(minSide * 0.20f * uiScale)));
        var buttonH = Math.Max(68, Math.Min(112, (int)(minSide * 0.13f * uiScale)));
        for (var i = 0; i < root.ChildCount; i++)
        {
            var child = root.GetChildAt(i);
            if (child is null) continue;
            if (child.LayoutParameters is FrameLayout.LayoutParams lp && child is Button)
            {
                // Joysticks are square and substantially larger than action buttons.
                if (Equals(child.Tag, "joystick"))
                {
                    var size = Math.Clamp((int)(minSide * 0.38f * uiScale), 120, 300);
                    lp.Width = size; lp.Height = size;
                }
                else
                {
                    lp.Width = buttonW; lp.Height = buttonH;
                }
                child.LayoutParameters = lp;
            }
        }
    }

    private void AddJoystick(FrameLayout root, MobileInputAction action, GravityFlags gravity, string labelKey)
    {
        var pad = new Button(_activity) { Text = _localization.Text(labelKey) };
        pad.Alpha = .75f;
        pad.Tag = "joystick";
        pad.SetOnTouchListener(new JoystickListener(_input, action));
        var size = Math.Max(180, Math.Min(300, (int)(Math.Min(_activity.Resources?.DisplayMetrics?.WidthPixels ?? 720, _activity.Resources?.DisplayMetrics?.HeightPixels ?? 480) * 0.38f)));
        var lp = new FrameLayout.LayoutParams(size, size) { Gravity = gravity };
        var margin = Math.Max(12, size / 10);
        lp.SetMargins(margin, margin, margin, margin);
        root.AddView(pad, lp);
    }

    private void AddButton(FrameLayout root, MobileInputAction action, string key, GravityFlags gravity, int offset = 0)
    {
        var button = new Button(_activity) { Text = _localization.Text(key) };
        button.SetOnTouchListener(new ButtonInputListener(_input, action));
        var dm = _activity.Resources?.DisplayMetrics;
        var minSide = Math.Min(dm?.WidthPixels ?? 720, dm?.HeightPixels ?? 480);
        var uiScale = Math.Clamp(_activity.GetSharedPreferences("the_veil_settings_v1", FileCreationMode.Private)?.GetFloat("ui_scale", 1f) ?? 1f, 0.75f, 1.35f);
        var width = Math.Clamp((int)(minSide * 0.20f * uiScale), 76, 170);
        var height = Math.Clamp((int)(minSide * 0.13f * uiScale), 52, 112);
        var gap = Math.Max(12, (int)(minSide * 0.025f));
        var lp = new FrameLayout.LayoutParams(width, height) { Gravity = gravity };
        if ((gravity & GravityFlags.Right) != 0) lp.RightMargin = gap;
        if ((gravity & GravityFlags.Left) != 0) lp.LeftMargin = gap;
        if ((gravity & GravityFlags.Top) != 0) lp.TopMargin = gap + (int)(offset * minSide / 720f);
        if ((gravity & GravityFlags.CenterVertical) != 0) lp.TopMargin = (int)(offset * minSide / 720f);
        root.AddView(button, lp);
    }

    private sealed class ButtonInputListener(IMobileInputRouter input, MobileInputAction action) : Java.Lang.Object, View.IOnTouchListener
    {
        public bool OnTouch(View? v, MotionEvent? e)
        {
            if (e is null) return false;
            if (e.ActionMasked is MotionEventActions.Down or MotionEventActions.PointerDown) input.SetButton(action, true);
            if (e.ActionMasked is MotionEventActions.Up or MotionEventActions.Cancel or MotionEventActions.PointerUp) input.SetButton(action, false);
            return true;
        }
    }

    private sealed class JoystickListener(IMobileInputRouter input, MobileInputAction action) : Java.Lang.Object, View.IOnTouchListener
    {
        public bool OnTouch(View? v, MotionEvent? e)
        {
            if (v is null || e is null) return false;
            var x = (e.GetX() / Math.Max(1f, v.Width) - .5f) * 2f;
            var y = -(e.GetY() / Math.Max(1f, v.Height) - .5f) * 2f;
            if (e.ActionMasked is MotionEventActions.Up or MotionEventActions.Cancel)
                input.SetJoystick(action, new InputVector(0, 0));
            else
                input.SetJoystick(action, new InputVector(Math.Clamp(x, -1, 1), Math.Clamp(y, -1, 1)));
            return true;
        }
    }
}
