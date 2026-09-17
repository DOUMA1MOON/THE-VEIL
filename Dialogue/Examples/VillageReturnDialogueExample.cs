using Game.Dialogue.Conditions;
using Game.Dialogue.Consequences;
using Game.Dialogue.Core;
using Game.Dialogue.Data;
using Game.Dialogue.Knowledge;
using Game.Dialogue.Localization;

namespace Game.Dialogue.Examples;

public static class VillageReturnDialogueExample
{
    public const string DialogueId = "village.return.first_contact";

    public static DialogueDefinition Create()
    {
        var knowsConflict = new KnowledgeCondition("knowledge.village.conflict.before.toa");
        var knowsDocument = new KnowledgeCondition("knowledge.village.fire.document");
        var trustHigh = new RelationshipCondition(trust: 35);
        var trustLow = new RelationshipCondition(trust: -20);

        return new DialogueDefinition(
            DialogueId, "arrival",
            [
                new DialogueNodeDefinition(
                    "arrival", "npc.village.eldar", DialogueParticipantKind.NPC,
                    new LocalizedDialogueText("dialogue.village.eldar.arrival"),
                    choices:
                    [
                        new DialogueChoiceDefinition(
                            "who", new LocalizedDialogueText("dialogue.village.choice.who"),
                            nextNodeId: "who"),
                        new DialogueChoiceDefinition(
                            "toa", new LocalizedDialogueText("dialogue.village.choice.toa"),
                            nextNodeId: "toa"),
                        new DialogueChoiceDefinition(
                            "conflict", new LocalizedDialogueText("dialogue.village.choice.conflict"),
                            conditions: [knowsConflict], nextNodeId: "conflict",
                            isCritical: true),
                        new DialogueChoiceDefinition(
                            "document", new LocalizedDialogueText("dialogue.village.choice.document"),
                            conditions: [knowsDocument], nextNodeId: "document")
                    ]),

                new DialogueNodeDefinition(
                    "who", "npc.village.eldar", DialogueParticipantKind.NPC,
                    new LocalizedDialogueText("dialogue.village.eldar.who"),
                    choices: [
                        new DialogueChoiceDefinition("leave", new LocalizedDialogueText("dialogue.common.leave"))
                    ]),

                new DialogueNodeDefinition(
                    "toa", "npc.village.eldar", DialogueParticipantKind.NPC,
                    new LocalizedDialogueText("dialogue.village.eldar.toa"),
                    choices: [
                        new DialogueChoiceDefinition("press", new LocalizedDialogueText("dialogue.village.choice.press"),
                            conditions: [trustHigh], nextNodeId: "night"),
                        new DialogueChoiceDefinition("leave", new LocalizedDialogueText("dialogue.common.leave"))
                    ]),

                new DialogueNodeDefinition(
                    "conflict", "npc.village.eldar", DialogueParticipantKind.NPC,
                    new LocalizedDialogueText("dialogue.village.eldar.conflict"),
                    choices: [
                        new DialogueChoiceDefinition("truth", new LocalizedDialogueText("dialogue.village.choice.truth"),
                            conditions: [trustHigh], nextNodeId: "night",
                            consequences: [
                                new LearnKnowledgeConsequence(new KnowledgeRecord(
                                    "knowledge.eldar.night.secret", KnowledgeType.Secret, "event.village.fire",
                                    KnowledgeTruthStatus.PartialTruth, "npc.village.eldar", 0.9f))
                            ]),
                        new DialogueChoiceDefinition("leave", new LocalizedDialogueText("dialogue.common.leave"))
                    ]),

                new DialogueNodeDefinition(
                    "document", "npc.village.eldar", DialogueParticipantKind.NPC,
                    new LocalizedDialogueText("dialogue.village.eldar.document"),
                    choices: [
                        new DialogueChoiceDefinition("confront", new LocalizedDialogueText("dialogue.village.choice.confront"),
                            nextNodeId: "night"),
                        new DialogueChoiceDefinition("leave", new LocalizedDialogueText("dialogue.common.leave"))
                    ]),

                new DialogueNodeDefinition(
                    "night", "npc.village.eldar", DialogueParticipantKind.NPC,
                    new LocalizedDialogueText("dialogue.village.eldar.night"),
                    conditions: [new NotCondition(trustLow)],
                    consequences: [
                        new LearnKnowledgeConsequence(new KnowledgeRecord(
                            "knowledge.village.toa.arrived.after", KnowledgeType.Fact, "event.village.fire",
                            KnowledgeTruthStatus.PartialTruth, "npc.village.eldar", 0.65f))
                    ],
                    choices: [
                        new DialogueChoiceDefinition("leave", new LocalizedDialogueText("dialogue.common.leave"))
                    ])
            ]);
    }

    public static void AddLocalization(DictionaryDialogueLocalization l)
    {
        l.Add("dialogue.village.eldar.arrival", DialogueLanguage.Russian, "Это они сделали.");
        l.Add("dialogue.village.eldar.arrival", DialogueLanguage.Uzbek, "Buni ular qilishdi.");
        l.Add("dialogue.village.eldar.arrival", DialogueLanguage.English, "They did this.");

        l.Add("dialogue.village.choice.who", DialogueLanguage.Russian, "Кто?");
        l.Add("dialogue.village.choice.who", DialogueLanguage.Uzbek, "Kim?");
        l.Add("dialogue.village.choice.who", DialogueLanguage.English, "Who?");

        l.Add("dialogue.village.choice.toa", DialogueLanguage.Russian, "TOA?");
        l.Add("dialogue.village.choice.toa", DialogueLanguage.Uzbek, "TOA?");
        l.Add("dialogue.village.choice.toa", DialogueLanguage.English, "TOA?");

        l.Add("dialogue.village.choice.conflict", DialogueLanguage.Russian, "Я видел следы. Здесь был конфликт ещё до их появления.");
        l.Add("dialogue.village.choice.conflict", DialogueLanguage.Uzbek, "Men izlarni ko‘rdim. Ular kelishidan oldin ham bu yerda mojaro bo‘lgan.");
        l.Add("dialogue.village.choice.conflict", DialogueLanguage.English, "I saw the traces. There was a conflict here before they appeared.");

        l.Add("dialogue.village.choice.document", DialogueLanguage.Russian, "Я нашёл документ о той ночи. Расскажи, что произошло.");
        l.Add("dialogue.village.choice.document", DialogueLanguage.Uzbek, "O‘sha tun haqidagi hujjatni topdim. Nima bo‘lganini ayt.");
        l.Add("dialogue.village.choice.document", DialogueLanguage.English, "I found a document about that night. Tell me what happened.");

        l.Add("dialogue.village.eldar.who", DialogueLanguage.Russian, "Люди TOA. Так говорят здесь.");
        l.Add("dialogue.village.eldar.who", DialogueLanguage.Uzbek, "TOA odamlari. Bu yerda shunday deyishadi.");
        l.Add("dialogue.village.eldar.who", DialogueLanguage.English, "TOA people. That is what they say here.");

        l.Add("dialogue.village.eldar.toa", DialogueLanguage.Russian, "Не произноси это имя так громко.");
        l.Add("dialogue.village.eldar.toa", DialogueLanguage.Uzbek, "Bu nomni bunchalik baland aytma.");
        l.Add("dialogue.village.eldar.toa", DialogueLanguage.English, "Do not say that name so loudly.");

        l.Add("dialogue.village.choice.press", DialogueLanguage.Russian, "Тогда расскажи, что произошло той ночью.");
        l.Add("dialogue.village.choice.press", DialogueLanguage.Uzbek, "Unda o‘sha kechasi nima bo‘lganini ayt.");
        l.Add("dialogue.village.choice.press", DialogueLanguage.English, "Then tell me what happened that night.");

        l.Add("dialogue.village.eldar.conflict", DialogueLanguage.Russian, "Ты не понимаешь. Всё началось раньше. Но я не хочу втягивать тебя.");
        l.Add("dialogue.village.eldar.conflict", DialogueLanguage.Uzbek, "Sen tushunmayapsan. Hammasi oldin boshlangan. Lekin seni bunga aralashtirmoqchi emasman.");
        l.Add("dialogue.village.eldar.conflict", DialogueLanguage.English, "You do not understand. It started earlier. But I do not want to drag you into it.");

        l.Add("dialogue.village.choice.truth", DialogueLanguage.Russian, "Я помогу тебе. Расскажи.");
        l.Add("dialogue.village.choice.truth", DialogueLanguage.Uzbek, "Men senga yordam beraman. Ayta qol.");
        l.Add("dialogue.village.choice.truth", DialogueLanguage.English, "I will help you. Tell me.");

        l.Add("dialogue.village.eldar.document", DialogueLanguage.Russian, "Где ты его нашёл? Такие вещи лучше никому не показывать.");
        l.Add("dialogue.village.eldar.document", DialogueLanguage.Uzbek, "Uni qayerdan topding? Bunday narsalarni hech kimga ko‘rsatmaganing ma’qul.");
        l.Add("dialogue.village.eldar.document", DialogueLanguage.English, "Where did you find it? You should not show things like that to anyone.");

        l.Add("dialogue.village.choice.confront", DialogueLanguage.Russian, "На документе другая версия событий.");
        l.Add("dialogue.village.choice.confront", DialogueLanguage.Uzbek, "Hujjatda voqealarning boshqa versiyasi bor.");
        l.Add("dialogue.village.choice.confront", DialogueLanguage.English, "The document gives a different version of events.");

        l.Add("dialogue.village.eldar.night", DialogueLanguage.Russian, "TOA пришла позже. Я не знаю всех причин. Но пожар начался до их вмешательства.");
        l.Add("dialogue.village.eldar.night", DialogueLanguage.Uzbek, "TOA keyinroq keldi. Barcha sabablarni bilmayman. Lekin yong‘in ular aralashishidan oldin boshlangan.");
        l.Add("dialogue.village.eldar.night", DialogueLanguage.English, "TOA arrived later. I do not know every reason. But the fire started before they intervened.");

        l.Add("dialogue.common.leave", DialogueLanguage.Russian, "Мне нужно идти.");
        l.Add("dialogue.common.leave", DialogueLanguage.Uzbek, "Men ketishim kerak.");
        l.Add("dialogue.common.leave", DialogueLanguage.English, "I have to go.");
    }
}