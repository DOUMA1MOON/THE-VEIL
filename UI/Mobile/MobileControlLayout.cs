namespace ToaGame.UI.Mobile;

public enum MobileScreenOrientation
{
    Portrait,
    Landscape,
    Any
}

public readonly record struct MobileControlInsets(
    float Left,
    float Top,
    float Right,
    float Bottom);

public readonly record struct MobileControlBounds(
    float X,
    float Y,
    float Width,
    float Height);

public interface IMobileControlLayout
{
    MobileScreenOrientation Orientation { get; }
    MobileControlBounds Joystick { get; }
    MobileControlBounds JumpButton { get; }
    MobileControlBounds RunButton { get; }
    MobileControlBounds CrouchButton { get; }
    MobileControlInsets SafeArea { get; }

    void Recalculate(
        float screenWidth,
        float screenHeight,
        float density,
        MobileControlInsets safeArea);
}
