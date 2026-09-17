namespace Game.Localization.Core;
public enum Language { RU, UZ, EN }
public static class LanguageExtensions { public static string Code(this Language l)=>l switch { Language.RU=>"ru",Language.UZ=>"uz",_=>"en"}; public static string LocaleTag(this Language l)=>l switch { Language.RU=>"ru-RU",Language.UZ=>"uz-UZ",_=>"en-US"}; public static Language FromCode(string? code)=>code?.ToLowerInvariant() switch {"uz"=>Language.UZ,"en"=>Language.EN,_=>Language.RU}; }
