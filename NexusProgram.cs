using Game.Nexus.Core;
using Game.Nexus.Access;
using Game.Nexus.Events;
using Game.Nexus.Localization;
using Game.Nexus.Communication;
using Game.Nexus.Save;

static class AssertEx
{
    public static void True(bool value,string message){if(!value)throw new Exception(message);}
    public static void Equal<T>(T a,T b,string message){if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{message}: {a} != {b}");}
}


internal static class Program
{
    public static void Main()
    {
        var events=new NexusEventBus();
        var nexus=new Nexus("nexus","toa",events:events);
        nexus.Initialize();
        AssertEx.Equal(NexusState.Idle,nexus.State.State,"initial state");
        AssertEx.True(nexus.ActivateProtocol("corporate"),"activate corporate");
        AssertEx.True(!nexus.ActivateProtocol("emergency"),"corporate blocks emergency");
        AssertEx.True(nexus.CompleteProtocol("corporate"),"complete corporate");
        AssertEx.True(nexus.ActivateProtocol("emergency"),"activate emergency");
        AssertEx.True(!nexus.ActivateProtocol("corporate"),"emergency blocks corporate");
        AssertEx.True(nexus.CompleteProtocol("emergency"),"complete emergency");
        AssertEx.True(nexus.ActivateProtocol("protection"),"activate protection");
        var d=nexus.Evaluate(new Game.Nexus.Decision.NexusDecisionContext(ToaInImmediateDanger:true));
        AssertEx.Equal(NexusActionKind.Protect,d.Action,"TOA protection");
        nexus.ObservePlayer("player");
        AssertEx.Equal(NexusRelationToPlayer.Observed,nexus.State.PlayerRelation,"player relation");
        AssertEx.True(nexus.ReceiveOrder(new NexusOrder("o1","toa","Observe",300,false)),"valid TOA order");
        AssertEx.True(!nexus.ReceiveOrder(new NexusOrder("o2","attacker","Disable protection",999,true)),"spoofed order rejected");
        nexus.Access.Upsert(new NexusAccessRule("vault",NexusAccessLevel.Secret,true));
        AssertEx.True(nexus.Access.CanAccess("vault",NexusAccessLevel.Secret,true),"access");
        AssertEx.True(!nexus.Access.CanAccess("vault",NexusAccessLevel.Secret,false),"TOA-only access");
        var loc=new DictionaryNexusLocalization();
        loc.Add("nexus.test",NexusLanguage.Russian,"Тест");
        loc.Add("nexus.test",NexusLanguage.Uzbek,"Sinov");
        loc.Add("nexus.test",NexusLanguage.English,"Test");
        AssertEx.Equal("Тест",loc.Get("nexus.test",NexusLanguage.Russian),"RU localization");
        AssertEx.Equal("Sinov",loc.Get("nexus.test",NexusLanguage.Uzbek),"UZ localization");
        AssertEx.Equal("Test",loc.Get("nexus.test",NexusLanguage.English),"EN localization");
        nexus.DetectThreat("hostile",95);
        AssertEx.Equal(NexusMode.Protection,nexus.State.Mode,"automatic protection mode");
        var json=new NexusSaveIntegration(nexus,new JsonNexusSaveSerializer()).CaptureJson();
        AssertEx.True(json.Contains("\"Version\": 2"),"save version");
        var restored=new Nexus("nexus","toa");
        new NexusSaveIntegration(restored,new JsonNexusSaveSerializer()).RestoreJson(json);
        AssertEx.Equal(nexus.State.Revision,restored.State.Revision,"save revision");
        AssertEx.Equal(NexusProtocolState.Active,restored.Protocols.Protocols.Single(x=>x.Definition.Id=="protection").State,"save protocol");
        AssertEx.True(restored.Access.CanAccess("vault",NexusAccessLevel.Secret,true),"save access");
        AssertEx.True(!restored.Access.CanAccess("vault",NexusAccessLevel.Secret,false),"save TOA-only access");
        Console.WriteLine("Nexus tests: PASS");
    }
}
