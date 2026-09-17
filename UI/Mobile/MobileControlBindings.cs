using Game.Characters.Interfaces;

namespace ToaGame.UI.Mobile;

public sealed class MobileControlBindings
{
    private readonly MobileInputState _input;
    private readonly ICharacterMovement _movement;

    public MobileControlBindings(
        MobileInputState input,
        ICharacterMovement movement)
    {
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _movement = movement ?? throw new ArgumentNullException(nameof(movement));
    }

    public void Update()
    {
        _movement.SetMoveInput(_input.Move.X, _input.Move.Y);
        _movement.SetRunRequested(_input.RunHeld);
        _movement.SetCrouching(_input.CrouchHeld);

        if (_input.JumpRequested)
        {
            _movement.RequestJump();
            _input.ConsumeJump();
        }
    }
}
