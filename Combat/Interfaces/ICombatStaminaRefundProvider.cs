namespace Game.Combat.Interfaces;

/// <summary>Optional rollback for stamina reservations that fail before an attack starts.</summary>
public interface ICombatStaminaRefundProvider
{
    void Refund(string entityId, float amount);
}
