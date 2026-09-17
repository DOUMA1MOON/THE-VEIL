namespace ToaGame.Settings.Controls;

public enum ControlDevice { KeyboardMouse, Controller, Mobile }
public sealed record ControlBinding(string Action, string Binding, ControlDevice Device);

public static class ControlBindingCodec {
 public static bool TryParse(string action, string value, out ControlBinding binding) {
  binding = new ControlBinding(action, string.Empty, ControlDevice.KeyboardMouse);
  if (string.IsNullOrWhiteSpace(value)) return false;
  var separator = value.IndexOf(':');
  if (separator <= 0 || separator == value.Length - 1) return false;
  if (!Enum.TryParse<ControlDevice>(value[..separator], true, out var device)) return false;
  var raw = value[(separator + 1)..].Trim();
  if (raw.Length == 0) return false;
  binding = new ControlBinding(action, raw, device);
  return true;
 }
 public static string Encode(ControlBinding binding) => $"{binding.Device}:{binding.Binding}";
}

public interface IControlsSettingsBridge { void Apply(IReadOnlyDictionary<string, ControlBinding> bindings); }

public sealed class ControlsRuntimeAdapter : ToaGame.Settings.Interfaces.ISettingApplier {
 private static readonly IReadOnlyDictionary<string,string> Actions = new Dictionary<string,string>(StringComparer.Ordinal) {
  ["controls.movement"]="Movement", ["controls.camera"]="Camera", ["controls.interaction"]="Interaction", ["controls.attack"]="Attack",
  ["controls.inventory"]="Inventory", ["controls.dialogue"]="Dialogue", ["controls.sprint"]="Sprint", ["controls.jump"]="Jump",
  ["controls.crouch"]="Crouch", ["controls.reload"]="Reload", ["controls.pause"]="Pause"
 };
 private readonly IControlsSettingsBridge _runtime;
 public ControlsRuntimeAdapter(IControlsSettingsBridge runtime) => _runtime = runtime;
 public void Apply(ToaGame.Settings.Core.SettingsState state) {
  var bindings = new Dictionary<string,ControlBinding>(StringComparer.Ordinal);
  foreach (var pair in Actions) {
   if (state.TryGet(pair.Key, out var value) && value.Value is string raw && ControlBindingCodec.TryParse(pair.Value, raw, out var binding)) bindings[pair.Value] = binding;
  }
  _runtime.Apply(bindings);
 }
}
