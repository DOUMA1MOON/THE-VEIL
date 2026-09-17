namespace Game.Characters.Interfaces
{
    public interface IInteractable
    {
        string InteractionId { get; }
        bool CanInteract(ICharacterInteractionContext context);
        void Interact(ICharacterInteractionContext context);
    }

    public interface ICharacterInteractionContext
    {
        string CharacterId { get; }
        float DistanceToTarget { get; }
        bool IsCharacterAvailable { get; }
    }
}
