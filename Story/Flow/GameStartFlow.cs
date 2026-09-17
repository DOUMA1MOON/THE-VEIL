namespace Game.Story.Flow
{
    public enum StartFlowStage
    {
        CorporationLogo,
        GameTitle,
        Motto,
        MainMenu
    }

    public static class GameStartFlow
    {
        public static readonly StartFlowStage[] Sequence =
        {
            StartFlowStage.CorporationLogo,
            StartFlowStage.GameTitle,
            StartFlowStage.Motto,
            StartFlowStage.MainMenu
        };

        public const string MottoKey = "intro.motto";
        public const string DefaultLanguage = "ru";
    }
}
