namespace Game.Story.FinalEncounter;

using Game.Story.Core;

public enum FinalEncounterPhase
{
    Active,
    PlayerDefeated,
    ToaIntervention,
    NexusRepositioned,
    TruthRevelation,
    Complete
}

public sealed record FinalEncounterSnapshot(
    int PlayerDefeatCount,
    FinalEncounterPhase Phase,
    bool NexusUsedFullPower,
    bool ToaAppeared,
    bool NexusRepositionedBehindToa,
    IReadOnlySet<string> StoryFlags);

/// <summary>
/// Controls the narrative beat of the final Nexus confrontation.
/// Nexus does not lose this encounter. After the configured number of player
/// defeats, TOA interrupts the fight and Nexus withdraws from the player's
/// immediate field of view, reappearing behind TOA.
/// </summary>
public sealed class FinalNexusEncounterController
{
    public const int DefaultDefeatsBeforeIntervention = 5;

    private readonly int _defeatsBeforeIntervention;
    private readonly HashSet<string> _flags = new(StringComparer.Ordinal);
    private int _playerDefeats;

    public FinalEncounterPhase Phase { get; private set; } = FinalEncounterPhase.Active;
    public bool NexusUsedFullPower { get; private set; } = false;
    public bool ToaAppeared { get; private set; }
    public bool NexusRepositionedBehindToa { get; private set; }

    public FinalNexusEncounterController(int defeatsBeforeIntervention = DefaultDefeatsBeforeIntervention)
    {
        if (defeatsBeforeIntervention < 4 || defeatsBeforeIntervention > 5)
            throw new ArgumentOutOfRangeException(nameof(defeatsBeforeIntervention),
                "Final intervention must occur after 4 or 5 player defeats.");
        _defeatsBeforeIntervention = defeatsBeforeIntervention;
    }

    public int RegisterPlayerDefeat()
    {
        if (Phase is FinalEncounterPhase.ToaIntervention or FinalEncounterPhase.NexusRepositioned
            or FinalEncounterPhase.TruthRevelation or FinalEncounterPhase.Complete)
            return _playerDefeats;

        _playerDefeats++;
        Phase = FinalEncounterPhase.PlayerDefeated;

        if (_playerDefeats >= _defeatsBeforeIntervention)
            TriggerToaIntervention();

        return _playerDefeats;
    }

    public void TriggerToaIntervention()
    {
        if (_playerDefeats < _defeatsBeforeIntervention)
            throw new InvalidOperationException("TOA intervention cannot occur before the configured defeat threshold.");

        Phase = FinalEncounterPhase.ToaIntervention;
        ToaAppeared = true;
        _flags.Add(StoryFlags.ToaInterruptedFinalBattle);
        _flags.Add(StoryFlags.NexusDidNotFightAtFullPower);
    }

    public void RepositionNexusBehindToa()
    {
        if (!ToaAppeared)
            throw new InvalidOperationException("TOA must appear before Nexus is repositioned.");

        NexusRepositionedBehindToa = true;
        Phase = FinalEncounterPhase.NexusRepositioned;
    }

    public void RevealTruth()
    {
        if (!NexusRepositionedBehindToa)
            throw new InvalidOperationException("Nexus must be repositioned before the truth revelation.");

        Phase = FinalEncounterPhase.TruthRevelation;
        _flags.Add(StoryFlags.NexusTruePowerSuspected);
        _flags.Add(StoryFlags.WorldTruthRevealed);
        _flags.Add(StoryFlags.HumanityIsNotInnocent);
    }

    public void Complete()
    {
        if (Phase != FinalEncounterPhase.TruthRevelation)
            throw new InvalidOperationException("Truth must be revealed before the encounter can complete.");

        Phase = FinalEncounterPhase.Complete;
        _flags.Add(StoryFlags.EndingTruthUnderstood);
    }

    public FinalEncounterSnapshot Capture() =>
        new(_playerDefeats, Phase, NexusUsedFullPower, ToaAppeared, NexusRepositionedBehindToa,
            new HashSet<string>(_flags, StringComparer.Ordinal));

    public void Restore(FinalEncounterSnapshot snapshot)
    {
        if (snapshot is null) throw new ArgumentNullException(nameof(snapshot));
        if (snapshot.PlayerDefeatCount < 0 || snapshot.PlayerDefeatCount > _defeatsBeforeIntervention)
            throw new ArgumentOutOfRangeException(nameof(snapshot));

        _playerDefeats = snapshot.PlayerDefeatCount;
        Phase = snapshot.Phase;
        NexusUsedFullPower = snapshot.NexusUsedFullPower;
        ToaAppeared = snapshot.ToaAppeared;
        NexusRepositionedBehindToa = snapshot.NexusRepositionedBehindToa;
        _flags.Clear();
        foreach (var flag in snapshot.StoryFlags) _flags.Add(flag);
    }

    public IReadOnlySet<string> Flags => _flags;
}
