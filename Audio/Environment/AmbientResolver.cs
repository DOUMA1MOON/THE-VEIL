using ToaGame.Audio.Core;
using ToaGame.Audio.Definitions;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.Environment;
public sealed class ConventionAmbientResolver : IAudioAmbientResolver
{
    private readonly IAudioDefinitionRepository _definitions;
    public ConventionAmbientResolver(IAudioDefinitionRepository definitions)=>_definitions=definitions??throw new ArgumentNullException(nameof(definitions));
    public bool TryResolve(AmbientContext context,out AudioDefinition definition){
        var env=Clean(context.EnvironmentId); var weather=context.Weather.ToString().ToLowerInvariant(); var phase=context.DayPhase.ToString().ToLowerInvariant();
        var candidates=new[]{
            $"ambient.{env}.{weather}.{phase}",
            $"ambient.{env}.{weather}",
            $"ambient.{env}.{phase}",
            $"ambient.{env}"
        };
        foreach(var key in candidates){if(!string.IsNullOrWhiteSpace(env)&&_definitions.TryGet(new AudioId(key),out definition!))return true;}
        definition=null!;return false;
    }
    private static string Clean(string? value)=>string.IsNullOrWhiteSpace(value)?"":value.Trim().ToLowerInvariant().Replace(' ','_');
}
