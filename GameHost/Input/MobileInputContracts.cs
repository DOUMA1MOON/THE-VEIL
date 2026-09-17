namespace GameHost.Input;

public enum MobileInputAction { Move, Look, Walk, Sprint, Crouch, Jump, Attack, Aim, Reload, Interact, Inventory, QuestLog, Map, Pause }

public readonly record struct InputVector(float X, float Y)
{
    public bool IsFinite => float.IsFinite(X) && float.IsFinite(Y);
    public float Magnitude => MathF.Sqrt(X * X + Y * Y);
}

public sealed record MobileInputState(
    InputVector Move,
    InputVector Look,
    bool Walk,
    bool Sprint,
    bool Crouch,
    bool Jump,
    bool Attack,
    bool Aim,
    bool Reload,
    bool Interact,
    bool Inventory,
    bool QuestLog,
    bool Map,
    bool Pause);

public interface IMobileInputRouter
{
    void SetJoystick(MobileInputAction joystick, InputVector value);
    void SetButton(MobileInputAction action, bool pressed);
    MobileInputState Snapshot();
    void ResetTransientButtons();
}

public sealed class MobileInputRouter : IMobileInputRouter
{
    private readonly object _gate = new();
    private InputVector _move, _look;
    private readonly HashSet<MobileInputAction> _pressed = [];

    public void SetJoystick(MobileInputAction joystick, InputVector value)
    {
        if (joystick is not (MobileInputAction.Move or MobileInputAction.Look)) throw new ArgumentException("Only Move/Look are joystick actions.", nameof(joystick));
        if (!value.IsFinite) throw new ArgumentOutOfRangeException(nameof(value));
        lock (_gate) { if (joystick == MobileInputAction.Move) _move = value; else _look = value; }
    }

    public void SetButton(MobileInputAction action, bool pressed)
    {
        if (action is MobileInputAction.Move or MobileInputAction.Look) throw new ArgumentException("Move/Look use joystick input.", nameof(action));
        lock (_gate) { if (pressed) _pressed.Add(action); else _pressed.Remove(action); }
    }

    public MobileInputState Snapshot()
    {
        lock (_gate) return new(_move, _look,
            _pressed.Contains(MobileInputAction.Walk), _pressed.Contains(MobileInputAction.Sprint), _pressed.Contains(MobileInputAction.Crouch),
            _pressed.Contains(MobileInputAction.Jump), _pressed.Contains(MobileInputAction.Attack),
            _pressed.Contains(MobileInputAction.Aim), _pressed.Contains(MobileInputAction.Reload),
            _pressed.Contains(MobileInputAction.Interact), _pressed.Contains(MobileInputAction.Inventory),
            _pressed.Contains(MobileInputAction.QuestLog), _pressed.Contains(MobileInputAction.Map),
            _pressed.Contains(MobileInputAction.Pause));
    }

    public void ResetTransientButtons()
    {
        lock (_gate) _pressed.RemoveWhere(a => a is MobileInputAction.Jump or MobileInputAction.Attack or MobileInputAction.Reload or MobileInputAction.Interact or MobileInputAction.Inventory or MobileInputAction.QuestLog or MobileInputAction.Map or MobileInputAction.Pause);
    }
}
