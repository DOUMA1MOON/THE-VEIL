using Game.Dialogue.Conditions;
using Game.Dialogue.Data;

namespace Game.Dialogue.Branching;

public sealed class DialogueBranchResolver
{
    public IReadOnlyList<DialogueChoiceDefinition> Resolve(DialogueNodeDefinition node, Services.DialogueRuntimeContext runtime) =>
        node.Choices.Where(x => x.Conditions.All(c => c.Evaluate(new DialogueEvaluationContext(runtime)))).ToList();
}