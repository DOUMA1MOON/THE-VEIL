namespace Game.Story.Localization;

public sealed record LocalizedStoryText(string Russian, string Uzbek, string English)
{
    public string Resolve(string languageCode) => languageCode?.ToLowerInvariant() switch
    {
        "uz" => Uzbek,
        "en" => English,
        _ => Russian
    };
}

public static class FinalEncounterTexts
{
    public static readonly LocalizedStoryText ToaStop = new(
        "Хватит.",
        "Bas.",
        "Enough.");

    public static readonly LocalizedStoryText NexusRevealed = new(
        "Он даже не сражался в полную силу.",
        "U hatto bor kuchi bilan jang qilmagan.",
        "He wasn't even fighting at full power.");

    public static readonly LocalizedStoryText WorldIsNotWhatItSeems = new(
        "Мир не такой, каким ты его представлял.",
        "Dunyo sen tasavvur qilgandek emas.",
        "The world is not what you thought it was.");

    public static readonly LocalizedStoryText HumanityIsNotInnocent = new(
        "Правда не всегда удобна. Люди тоже способны создавать разрушение, которое потом называют чужой виной.",
        "Haqiqat har doim ham qulay emas. Odamlar ham vayronagarchilik yaratishi mumkin, keyin esa aybni boshqalarga yuklaydi.",
        "Truth is not always comfortable. People can create destruction themselves, then place the blame on someone else.");
}
