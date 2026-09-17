namespace Game.NPC.Interfaces;

public interface INPCWeatherProvider
{
    string CurrentWeatherKey { get; }
    bool IsUnsafeForNPCs { get; }
    bool ShouldSeekShelter(string npcId);
}
