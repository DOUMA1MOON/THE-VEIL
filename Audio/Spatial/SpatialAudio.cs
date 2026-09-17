using ToaGame.Audio.Core;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Spatial;
public readonly record struct SpatialState(AudioTransform Listener, AudioTransform Source, float Distance, float DirectionDot, float Gain);
public sealed class SpatialCalculator
{
    public SpatialState Calculate(AudioTransform listener, AudioTransform source, Attenuation attenuation, float baseGain=1f){var x=source.Position.X-listener.Position.X;var y=source.Position.Y-listener.Position.Y;var z=source.Position.Z-listener.Position.Z;var d=MathF.Sqrt(x*x+y*y+z*z);var t=Math.Clamp((d-attenuation.MinDistance)/Math.Max(.001f,attenuation.MaxDistance-attenuation.MinDistance),0f,1f);var gain=Math.Max(0f,baseGain)*MathF.Pow(1f-t,Math.Max(.01f,attenuation.Rolloff));var len=MathF.Sqrt(x*x+y*y+z*z);var fx=listener.Forward.X;var fy=listener.Forward.Y;var fz=listener.Forward.Z;var fl=MathF.Sqrt(fx*fx+fy*fy+fz*fz);var dot=(len>.001f&&fl>.001f)?Math.Clamp((fx*x+fy*y+fz*z)/(fl*len),-1f,1f):0f;return new(listener,source,d,dot,gain);}
}
public interface ISpatialAudioRouter { void SetListener(IAudioListener listener); }
