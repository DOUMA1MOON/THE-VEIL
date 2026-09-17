namespace Game.Settings.Graphics
{
    public sealed record WorldVisualSettings(
        string QualityPreset = "High",
        int TargetFps = 60,
        bool VSync = true,
        bool DynamicResolution = true,
        bool VolumetricClouds = true,
        bool RealisticLighting = true,
        bool HighQualityShadows = true,
        bool Reflections = true,
        bool FoliageDetail = true,
        float ViewDistance = 1.0f);
}
