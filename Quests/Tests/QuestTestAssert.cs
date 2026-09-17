namespace Game.Quests.Tests;

public static class QuestTestAssert
{
    public static void True(bool value,string message){if(!value)throw new Exception("ASSERT TRUE FAILED: "+message);}
    public static void False(bool value,string message){if(value)throw new Exception("ASSERT FALSE FAILED: "+message);}
    public static void Equal<T>(T expected,T actual,string message){if(!EqualityComparer<T>.Default.Equals(expected,actual))throw new Exception($"ASSERT EQUAL FAILED: expected={expected}, actual={actual}: {message}");}
}
