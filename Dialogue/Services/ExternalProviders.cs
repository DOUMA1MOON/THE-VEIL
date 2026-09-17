namespace Game.Dialogue.Services;

public interface IDialogueWorldState
{
    bool HasFlag(string key);
    void SetFlag(string key, bool value);
    bool IsLocation(string locationId);
    bool HasEvent(string eventId);
}

public interface IDialogueTimeProvider
{
    int MinuteOfDay { get; }
    DayOfWeek DayOfWeek { get; }
    bool IsNight { get; }
    bool IsInRange(int startMinute, int endMinute)
    {
        var minute = ((MinuteOfDay % 1440) + 1440) % 1440;
        startMinute = ((startMinute % 1440) + 1440) % 1440;
        endMinute = ((endMinute % 1440) + 1440) % 1440;
        return startMinute <= endMinute ? minute >= startMinute && minute <= endMinute : minute >= startMinute || minute <= endMinute;
    }
}

public interface IDialogueCombatHistory
{
    bool HasEvent(string eventId);
}

public interface IDialogueReputationProvider
{
    float Get(string key);
}