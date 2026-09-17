namespace Game.Nexus.Localization;
public static class DefaultNexusTexts
{
    public static void Register(INexusLocalization localization)
    {
        if(localization is not DictionaryNexusLocalization d) return;
        Add(d,"nexus.butler.ready","Разумеется, сэр.","Albatta, janob.","Certainly, sir.");
        Add(d,"nexus.butler.already_handled","Я уже позаботился об этом.","Men bu haqda allaqachon g‘amxo‘rlik qildim.","I have already taken care of it.");
        Add(d,"nexus.butler.allow_work","Если позволите мне работать, сэр — около четырёх минут.","Agar ishlashimga ruxsat bersangiz, janob — taxminan to‘rt daqiqa.","If you allow me to work, sir — approximately four minutes.");
        Add(d,"nexus.butler.diplomatic","Это дипломатичный ответ.","Bu diplomatik javob.","That is a diplomatic answer.");
        Add(d,"nexus.protection.activated","Протокол защиты активирован.","Himoya protokoli faollashtirildi.","Protection protocol activated.");
        Add(d,"nexus.analysis.insufficient","Недостаточно данных для надёжного вывода.","Ishonchli xulosa uchun ma’lumot yetarli emas.","Insufficient data for a reliable conclusion.");
    }
    private static void Add(DictionaryNexusLocalization d,string key,string ru,string uz,string en)
    {
        d.Add(key,NexusLanguage.Russian,ru);d.Add(key,NexusLanguage.Uzbek,uz);d.Add(key,NexusLanguage.English,en);
    }
}
