using System.Text.Json;
using ToaGame.Settings.Core;
using ToaGame.Settings.Interfaces;
namespace ToaGame.Settings.Save;

public sealed class SettingsPersistenceException : IOException { public SettingsPersistenceException(string message, Exception inner) : base(message, inner) { } }

public sealed class JsonSettingsStore : ISettingsStore {
 private readonly string _path;
 public JsonSettingsStore(string path) => _path=string.IsNullOrWhiteSpace(path)?throw new ArgumentException("Path is required.",nameof(path)):path;
 public SettingsState Load() {
  if(!File.Exists(_path)) return new();
  try { using var doc=JsonDocument.Parse(File.ReadAllText(_path)); if(doc.RootElement.ValueKind!=JsonValueKind.Object) throw new JsonException("Settings root must be an object."); var s=new SettingsState(); foreach(var p in doc.RootElement.EnumerateObject()) s[p.Name]=new SettingValue(Read(p.Value)); return s; }
  catch(Exception ex) when(ex is JsonException or IOException or UnauthorizedAccessException) { BackupCorruptFile(); return new(); }
 }
 public void Save(SettingsState state) {
  try { var full=Path.GetFullPath(_path); var dir=Path.GetDirectoryName(full); if(!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir); var data=state.Values.ToDictionary(x=>x.Key,x=>x.Value.Value); var tmp=full+".tmp"; File.WriteAllText(tmp,JsonSerializer.Serialize(data,new JsonSerializerOptions{WriteIndented=true})); File.Move(tmp,full,true); }
  catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException) { try { var tmp=Path.GetFullPath(_path)+".tmp"; if(File.Exists(tmp)) File.Delete(tmp); } catch { } throw new SettingsPersistenceException($"Unable to save settings to '{_path}'.",ex); }
 }
 public void Clear() { try { if(File.Exists(_path)) File.Delete(_path); } catch(Exception ex) when(ex is IOException or UnauthorizedAccessException) { throw new SettingsPersistenceException($"Unable to clear settings at '{_path}'.",ex); } }
 private void BackupCorruptFile() { try { if(!File.Exists(_path)) return; var backup=_path+".corrupt-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff",System.Globalization.CultureInfo.InvariantCulture); File.Move(_path,backup,true); } catch { } }
 static object Read(JsonElement e)=>e.ValueKind switch { JsonValueKind.True=>true, JsonValueKind.False=>false, JsonValueKind.Number=>e.TryGetInt64(out var l)?l:e.GetDouble(), JsonValueKind.String=>e.GetString()??"", _=>e.ToString() };
}
