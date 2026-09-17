using ToaGame.Settings.Core;
using System.Globalization;
using System.Text.RegularExpressions;
namespace ToaGame.Settings.Validation;

public sealed class SettingsValidator {
 private static readonly Regex ResolutionPattern = new(@"^(?<width>\d{3,5})x(?<height>\d{3,5})$", RegexOptions.CultureInvariant | RegexOptions.Compiled);
 public IReadOnlyList<string> ValidateDefinitions(IEnumerable<SettingDefinition> definitions) {
  var errors = new List<string>(); var seen = new HashSet<string>(StringComparer.Ordinal);
  foreach (var d in definitions) {
   if (string.IsNullOrWhiteSpace(d.Id)) errors.Add("Setting has empty id.");
   else if (!seen.Add(d.Id)) errors.Add($"Duplicate setting '{d.Id}'.");
   if (d.DefaultValue is null) errors.Add($"Setting '{d.Id}' has no default value.");
   if (d.Type == SettingType.Enum && (d.AllowedValues is null || d.AllowedValues.Count == 0)) errors.Add($"Enum setting '{d.Id}' has no allowed values.");
   if (d.Minimum is not null && d.Maximum is not null && TryCompare(d.Minimum,d.Maximum,out var cmp) && cmp > 0) errors.Add($"Setting '{d.Id}' has invalid range.");
   if (d.Type == SettingType.Enum && d.DefaultValue is string def && d.AllowedValues is not null && !d.AllowedValues.Contains(def,StringComparer.Ordinal)) errors.Add($"Setting '{d.Id}' default is not allowed.");
   if (d.RequiresConfirmation && d.Id.Length == 0) errors.Add("Confirmed setting has empty id.");
  }
  return errors;
 }
 public bool TryValidate(SettingDefinition d, SettingValue v, out string error) {
  error = ""; if (v.Value is null) { error=$"Setting '{d.Id}' has null value."; return false; }
  try {
   switch (d.Type) {
    case SettingType.Bool: if (v.Value is not bool) throw new InvalidOperationException(); break;
    case SettingType.Float: { var f=v.As<float>(); if(float.IsNaN(f)||float.IsInfinity(f)) throw new InvalidOperationException(); if(d.Minimum is not null && f < Convert.ToSingle(d.Minimum,CultureInfo.InvariantCulture)) throw new InvalidOperationException(); if(d.Maximum is not null && f > Convert.ToSingle(d.Maximum,CultureInfo.InvariantCulture)) throw new InvalidOperationException(); break; }
    case SettingType.Int: { var i=v.As<int>(); if(d.Minimum is not null && i < Convert.ToInt32(d.Minimum,CultureInfo.InvariantCulture)) throw new InvalidOperationException(); if(d.Maximum is not null && i > Convert.ToInt32(d.Maximum,CultureInfo.InvariantCulture)) throw new InvalidOperationException(); break; }
    case SettingType.String: { var str=v.As<string>(); if(d.Id == "graphics.resolution" && !IsValidResolution(str)) throw new InvalidOperationException(); if(d.Id.StartsWith("controls.",StringComparison.Ordinal) && !ToaGame.Settings.Controls.ControlBindingCodec.TryParse(d.Id,str,out _)) throw new InvalidOperationException(); break; }
    case SettingType.Enum: { var s=v.As<string>(); if(d.AllowedValues is null || !d.AllowedValues.Contains(s,StringComparer.Ordinal)) throw new InvalidOperationException(); break; }
   }
  } catch { error=$"Invalid value for setting '{d.Id}'."; return false; }
  return true;
 }
 public static bool IsValidResolution(string value) {
  var match=ResolutionPattern.Match(value ?? string.Empty);
  if(!match.Success) return false;
  if(!int.TryParse(match.Groups["width"].Value,NumberStyles.None,CultureInfo.InvariantCulture,out var w) || !int.TryParse(match.Groups["height"].Value,NumberStyles.None,CultureInfo.InvariantCulture,out var h)) return false;
  return w >= 320 && w <= 7680 && h >= 240 && h <= 4320;
 }
 private static bool TryCompare(object a, object b, out int result) { result=0; if(a.GetType()!=b.GetType()) return false; if(a is IComparable c) { result=c.CompareTo(b); return true; } return false; }
}
