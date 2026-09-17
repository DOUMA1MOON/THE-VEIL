namespace ToaGame.Audio.Core;

internal static class MathEx
{
    public static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
}
