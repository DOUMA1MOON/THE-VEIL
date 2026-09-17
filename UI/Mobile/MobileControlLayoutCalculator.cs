namespace ToaGame.UI.Mobile;

public sealed class MobileControlLayoutCalculator : IMobileControlLayout
{
    public MobileScreenOrientation Orientation { get; private set; } = MobileScreenOrientation.Any;
    public MobileControlBounds Joystick { get; private set; }
    public MobileControlBounds JumpButton { get; private set; }
    public MobileControlBounds RunButton { get; private set; }
    public MobileControlBounds CrouchButton { get; private set; }
    public MobileControlInsets SafeArea { get; private set; }

    public void Recalculate(
        float screenWidth,
        float screenHeight,
        float density,
        MobileControlInsets safeArea)
    {
        if (screenWidth <= 0 || screenHeight <= 0) return;

        SafeArea = safeArea;
        Orientation = screenWidth >= screenHeight
            ? MobileScreenOrientation.Landscape
            : MobileScreenOrientation.Portrait;

        var minSide = MathF.Min(screenWidth, screenHeight);
        var scale = Math.Clamp(minSide / 720f, 0.75f, 1.35f);

        var joystickSize = 150f * scale;
        var actionSize = 86f * scale;
        var gap = 18f * scale;
        var margin = 24f * scale;

        var left = safeArea.Left + margin;
        var bottom = screenHeight - safeArea.Bottom - margin;

        Joystick = new MobileControlBounds(
            left,
            bottom - joystickSize,
            joystickSize,
            joystickSize);

        var right = screenWidth - safeArea.Right - margin;
        var jumpX = right - actionSize;
        var jumpY = bottom - actionSize;

        JumpButton = new MobileControlBounds(
            jumpX, jumpY, actionSize, actionSize);

        RunButton = new MobileControlBounds(
            jumpX - actionSize - gap,
            jumpY,
            actionSize,
            actionSize);

        CrouchButton = new MobileControlBounds(
            jumpX,
            jumpY - actionSize - gap,
            actionSize,
            actionSize);
    }
}
