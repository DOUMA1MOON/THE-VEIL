namespace GameHost.Runtime;

using GameHost.Adapters;

public static class DefaultGameHostComposition
{
    public static GameHostComposition Create()
    {
        ISystemAdapter[] adapters =
        [
            new WorldAdapter(),
            new CharactersAdapter(),
            new NPCAdapter(),
            new CombatAdapter(),
            new InventoryAdapter(),
            new QuestsAdapter(),
            new DialogueAdapter(),
            new NexusAdapter(),
            new AudioAdapter(),
            new SaveSystemAdapter(),
            new SettingsAdapter(),
            new StoryAdapter(),
            new UIAdapter(),
            new ThreeDAdapter()
        ];

        return new GameHostComposition(adapters);
    }
}
