using ToaGame.Settings.Core; using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Graphics;
public interface IGraphicsRuntime { void Apply(GraphicsSettings settings); }
public sealed class GraphicsRuntimeAdapter : ISettingApplier {
 private readonly IGraphicsRuntime _runtime;
 public GraphicsRuntimeAdapter(IGraphicsRuntime runtime)=>_runtime=runtime;
 public void Apply(SettingsState s){
  string GetS(string id,string fallback)=>s.TryGet(id,out var v)?v.As<string>():fallback;
  int GetI(string id,int fallback)=>s.TryGet(id,out var v)?v.As<int>():fallback;
  bool GetB(string id,bool fallback)=>s.TryGet(id,out var v)?v.As<bool>():fallback;
  var q=Enum.TryParse<GraphicsQuality>(GetS("graphics.quality","High"),true,out var quality)?quality:GraphicsQuality.High;
  var shadows=Enum.TryParse<GraphicsQuality>(GetS("graphics.shadows","High"),true,out var sh)?sh:GraphicsQuality.High;
  var textures=Enum.TryParse<GraphicsQuality>(GetS("graphics.textures","High"),true,out var tx)?tx:GraphicsQuality.High;
  var effects=Enum.TryParse<GraphicsQuality>(GetS("graphics.effects","High"),true,out var ef)?ef:GraphicsQuality.High;
  _runtime.Apply(new GraphicsSettings(quality,GetS("graphics.resolution","1920x1080"),GetB("graphics.fullscreen",true),GetI("graphics.fps_limit",60),GetB("graphics.vsync",true),shadows,textures,effects,GetI("graphics.view_distance",100),GetS("graphics.anti_aliasing","TAA")));
 }
}
