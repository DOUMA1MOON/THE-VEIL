namespace ToaGame.Settings.Graphics;
public enum GraphicsQuality { Low, Medium, High, Ultra }
public sealed record GraphicsSettings(GraphicsQuality Quality,string Resolution,bool Fullscreen,int FpsLimit,bool VSync,GraphicsQuality Shadows,GraphicsQuality Textures,GraphicsQuality Effects,int ViewDistance,string AntiAliasing);
public interface IGraphicsSettingsAdapter { void Apply(GraphicsSettings settings); }
