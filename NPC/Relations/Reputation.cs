using System;
using System.Collections.Generic;

namespace Game.NPC.Relations;

public sealed class NPCReputation
{
    private readonly Dictionary<string,float> _scores=new(StringComparer.Ordinal);
    public float Get(string key)=>_scores.TryGetValue(key,out var v)?v:0f;
    public void Set(string key,float value){if(!string.IsNullOrWhiteSpace(key)&&!float.IsNaN(value)&&!float.IsInfinity(value))_scores[key]=Math.Clamp(value,-100f,100f);}
    public IReadOnlyDictionary<string,float> Snapshot()=>new Dictionary<string,float>(_scores);
}
