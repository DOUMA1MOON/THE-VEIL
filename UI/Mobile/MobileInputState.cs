namespace ToaGame.UI.Mobile;

public readonly record struct MobileMoveInput(float X, float Y);

public sealed class MobileInputState
{
    public MobileMoveInput Move { get; private set; }
    public bool JumpRequested { get; private set; }
    public bool RunHeld { get; private set; }
    public bool CrouchHeld { get; private set; }

    public void SetMove(float x, float y)
        => Move = new MobileMoveInput(
            Math.Clamp(x, -1f, 1f),
            Math.Clamp(y, -1f, 1f));

    public void RequestJump() => JumpRequested = true;
    public void SetRunHeld(bool value) => RunHeld = value;
    public void SetCrouchHeld(bool value) => CrouchHeld = value;

    public void ConsumeJump() => JumpRequested = false;

    public void Reset()
    {
        Move = default;
        JumpRequested = false;
        RunHeld = false;
        CrouchHeld = false;
    }
}
