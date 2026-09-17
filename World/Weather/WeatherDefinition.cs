namespace Game.World.Weather
{
    public enum WeatherType
    {
        Clear,
        PartlyCloudy,
        Overcast,
        Rain,
        HeavyRain,
        Storm,
        Fog,
        Mist,
        Snow,
        Wind
    }

    public sealed record WeatherDefinition(
        WeatherType Type,
        float Intensity,
        float VisibilityMultiplier,
        bool AffectsLighting,
        bool AffectsAudio,
        bool AffectsMovement,
        bool AffectsNpcBehaviour);
}
