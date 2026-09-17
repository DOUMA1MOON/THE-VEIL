using System;

namespace Game.NPC.AI;

public sealed class NPCNeeds
{
    public float Hunger { get; private set; }
    public float Thirst { get; private set; }
    public float Fatigue { get; private set; }
    public float Safety { get; private set; } = 1f;
    public float Social { get; private set; }

    public bool NeedsFood => Hunger >= 0.70f;
    public bool NeedsDrink => Thirst >= 0.70f;
    public bool NeedsRest => Fatigue >= 0.70f;
    public bool NeedsSocial => Social >= 0.75f;
    public bool FeelsUnsafe => Safety <= 0.30f;

    public void Tick(float deltaTime, float activity = 0f)
    {
        if (deltaTime <= 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime)) return;
        Hunger = Math.Clamp(Hunger + deltaTime * 0.0008f, 0f, 1f);
        Thirst = Math.Clamp(Thirst + deltaTime * 0.001f, 0f, 1f);
        Fatigue = Math.Clamp(Fatigue + deltaTime * (0.0007f + Math.Max(0f, activity) * 0.0003f), 0f, 1f);
        Social = Math.Clamp(Social + deltaTime * 0.0002f, 0f, 1f);
    }

    public void Eat(float amount = 0.5f) => Hunger = Reduce(Hunger, amount);
    public void Drink(float amount = 0.5f) => Thirst = Reduce(Thirst, amount);
    public void Sleep(float amount = 0.5f) => Fatigue = Reduce(Fatigue, amount);
    public void Socialize(float amount = 0.5f) => Social = Reduce(Social, amount);
    public void SetSafety(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value)) return;
        Safety = Math.Clamp(value, 0f, 1f);
    }

    private static float Reduce(float current, float amount) =>
        float.IsNaN(amount) || float.IsInfinity(amount) ? current : Math.Clamp(current - Math.Max(0f, amount), 0f, 1f);
    public void Restore(float hunger, float thirst, float fatigue, float safety, float social)
    {
        Hunger = RestoreValue(hunger);
        Thirst = RestoreValue(thirst);
        Fatigue = RestoreValue(fatigue);
        Safety = RestoreValue(safety);
        Social = RestoreValue(social);
    }

    private static float RestoreValue(float value) =>
        float.IsNaN(value) || float.IsInfinity(value) ? 0f : Math.Clamp(value, 0f, 1f);
}
