namespace ToaGame.Settings.Accessibility;
public interface IAccessibilitySettingsBridge { void Apply(AccessibilitySettings settings); }
public sealed record AccessibilitySettings(int TextSize,int UiScale,string ColorMode,bool ReducedMotion,bool AudioAssistance);
