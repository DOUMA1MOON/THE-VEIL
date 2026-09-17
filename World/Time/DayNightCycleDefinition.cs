namespace Game.World.Time
{
    public sealed record DayNightCycleDefinition(
        float DayLengthMinutes = 48f,
        float SunriseHour = 6.0f,
        float SunsetHour = 19.5f,
        bool DynamicSky = true,
        bool DynamicSun = true,
        bool DynamicMoon = true,
        bool DynamicStars = true);
}
