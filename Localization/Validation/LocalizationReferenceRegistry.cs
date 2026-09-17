using Game.Localization.Core;
namespace Game.Localization.Validation;
public sealed class LocalizationReferenceRegistry {private readonly HashSet<LocalizationKey> _references=[];public LocalizationReferenceRegistry Register(LocalizationKey key){_references.Add(key);return this;}public LocalizationReferenceRegistry RegisterAll(IEnumerable<LocalizationKey> keys){_references.UnionWith(keys);return this;}public IReadOnlySet<LocalizationKey> All()=>_references;}
