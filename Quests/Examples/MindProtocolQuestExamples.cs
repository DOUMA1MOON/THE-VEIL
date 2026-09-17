using Game.Quests.Conditions;
using Game.Quests.Core;
using Game.Quests.Effects;

namespace Game.Quests.Examples;

public static class MindProtocolQuestExamples
{
    public static Quest MainInvestigation()
    {
        return new Quest("mind_protocol_01",QuestType.Main,"quest.mind01.title","quest.mind01.description",new[]
        {
            new QuestStage("return_home",new[]{new QuestObjective("reach_village",ObjectiveType.ReachLocation,"home_village",1,localizationKey:"quest.mind01.obj.reach_village")}, "question_survivors"),
            new QuestStage("question_survivors",new[]{
                new QuestObjective("talk_elder",ObjectiveType.TalkToNpc,"village_elder",1,localizationKey:"quest.mind01.obj.talk_elder"),
                new QuestObjective("find_damage_evidence",ObjectiveType.FindEvidence,"burned_archive",1,QuestVisibility.Hidden,localizationKey:"quest.mind01.obj.evidence")
            },"first_lead"),
            new QuestStage("first_lead",new[]{new QuestObjective("find_company_record",ObjectiveType.FindItem,"old_company_record",1,localizationKey:"quest.mind01.obj.record")},"truth_seed"),
            new QuestStage("truth_seed",new[]{new QuestObjective("make_direction_choice",ObjectiveType.MakeChoice,null,1,localizationKey:"quest.mind01.obj.choice")},choices:new[]{
                new QuestChoice("follow_official_story","quest.mind01.choice.official","investigate_toa",effects:new[]{new SetFlagEffect("trust_official_story")}),
                new QuestChoice("question_the_story","quest.mind01.choice.question","investigate_village",effects:new[]{new SetFlagEffect("questioned_story")})
            }),
            new QuestStage("investigate_toa",new[]{new QuestObjective("find_toa_trace",ObjectiveType.FindEvidence,"toa_trace",1,localizationKey:"quest.mind01.obj.toa_trace")},"ending"),
            new QuestStage("investigate_village",new[]{new QuestObjective("find_village_secret",ObjectiveType.FindEvidence,"hidden_village_archive",1,localizationKey:"quest.mind01.obj.village_secret")},"ending"),
            new QuestStage("ending",new[]{new QuestObjective("receive_new_information",ObjectiveType.PerformAction,"mind_protocol_revelation",1,QuestVisibility.Hidden)} )
        });
    }

    public static Quest SideQuest(){return new Quest("side_missing_worker",QuestType.Side,"quest.side.worker.title","quest.side.worker.description",new[]{
        new QuestStage("find",new[]{new QuestObjective("locate",ObjectiveType.FindNpc,"worker_07")},"return"),
        new QuestStage("return",new[]{new QuestObjective("talk",ObjectiveType.TalkToNpc,"worker_07")})
    },completionRewards:new[]{new QuestReward("worker_reward",new[]{new GrantItemEffect("money_small",50)})});}

    public static Quest MultiPath(){return new Quest("side_information",QuestType.Investigation,"quest.info.title","quest.info.description",new[]{
        new QuestStage("get_info",new[]{new QuestObjective("collect",ObjectiveType.FindEvidence,"archive_file")},"decision"),
        new QuestStage("decision",new[]{new QuestObjective("choose",ObjectiveType.MakeChoice,null)},choices:new[]{
            new QuestChoice("pay","quest.info.choice.pay","after",effects:new QuestEffect[]{new SetFlagEffect("used_payment",global:true)}),
            new QuestChoice("steal","quest.info.choice.steal","after",effects:new QuestEffect[]{new SetFlagEffect("used_theft",global:true)}),
            new QuestChoice("negotiate","quest.info.choice.negotiate","after",effects:new QuestEffect[]{new SetFlagEffect("used_negotiation",global:true)})
        }),
        new QuestStage("after",new[]{new QuestObjective("deliver",ObjectiveType.DeliverItem,"archive_file")})
    });}
    public static Quest FalseInformation(){return new Quest("hidden_false_story",QuestType.Hidden,"quest.false.title","quest.false.description",new[]{
        new QuestStage("accepted_claim",new[]{new QuestObjective("hear_claim",ObjectiveType.TalkToNpc,"witness_01")},"contradiction"),
        new QuestStage("contradiction",new[]{new QuestObjective("find_counter_document",ObjectiveType.FindEvidence,"village_log")},"reinterpretation",hidden:true),
        new QuestStage("reinterpretation",new[]{new QuestObjective("trigger_reassessment",ObjectiveType.PerformAction,"reassess_event",1,QuestVisibility.Hidden)})
    },visibility:QuestVisibility.Hidden,startConditions:new[]{new CompletedQuestCondition("mind_protocol_01")});}
}
