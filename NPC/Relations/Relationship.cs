using System;

namespace Game.NPC.Relations;

public sealed class NPCRelationship
{
    public float Trust { get; private set; }
    public float Respect { get; private set; }
    public float Fear { get; private set; }
    public float Friendship { get; private set; }
    public float Hostility { get; private set; }
    public float Reputation { get; private set; }

    public NPCRelationship(float trust=0,float respect=0,float fear=0,float friendship=0,float hostility=0,float reputation=0) =>
        Restore(trust,respect,fear,friendship,hostility,reputation);

    public void Modify(float trust=0,float respect=0,float fear=0,float friendship=0,float hostility=0,float reputation=0) =>
        Restore(Trust+trust,Respect+respect,Fear+fear,Friendship+friendship,Hostility+hostility,Reputation+reputation);

    public float OverallScore => Math.Clamp((Trust + Friendship + Respect - Hostility - Fear) / 5f, -100f, 100f);

    public void Restore(float trust,float respect,float fear,float friendship,float hostility,float reputation)
    {
        Trust=Clamp(trust); Respect=Clamp(respect); Fear=Clamp(fear); Friendship=Clamp(friendship); Hostility=Clamp(hostility); Reputation=Clamp(reputation);
    }
    private static float Clamp(float v)=>float.IsNaN(v)||float.IsInfinity(v)?0f:Math.Clamp(v,-100f,100f);
}
