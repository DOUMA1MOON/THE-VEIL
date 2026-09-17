using Game.Localization.Core;
namespace Game.Localization.Events;
public delegate void LanguageChangedListener(Language language);
public sealed class LocalizationEvents { private readonly HashSet<LanguageChangedListener> _listeners=[]; public void Add(LanguageChangedListener listener)=>_listeners.Add(listener); public void Remove(LanguageChangedListener listener)=>_listeners.Remove(listener); public void Emit(Language language){foreach(var l in _listeners.ToArray()) l(language);} }
