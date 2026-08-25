using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public const int MinReputation = 0;
    public const int MaxReputation = 100;
    public const int MinBurnout = 0;
    public const int MaxBurnout = 100;

    [Header("Career Stats")]
    public int reputation = MaxReputation;
    public int burnout = MinBurnout;
    public event System.Action OnStatsChanged;

    public void ApplyPenalty(int reputationDelta, int burnoutDelta)
    {
        reputation = Mathf.Clamp(reputation + reputationDelta, MinReputation, MaxReputation);
        burnout = Mathf.Clamp(burnout + burnoutDelta, MinBurnout, MaxBurnout);
        OnStatsChanged?.Invoke();
    }

    public void ApplyDeathPenalty(DeathCause cause)
    {
        var (repDelta, burnoutDelta) = GetDeathPenalty(cause);
        ApplyPenalty(repDelta, burnoutDelta);
    }

    private static (int reputation, int burnout) GetDeathPenalty(DeathCause cause) => cause switch
    {
        DeathCause.NaturalProgression       => (-5,  15),
        DeathCause.UntreatedReaction        => (-15, 20),
        DeathCause.WrongTreatment           => (-25, 25),
        DeathCause.MissedSafetyPrecondition => (-25, 25),
        DeathCause.AllergicReaction         => (-35, 30),
        DeathCause.DrugInteraction          => (-35, 30),
        DeathCause.Overdose                 => (-35, 30),
        _                                   => (-20, 20)
    };
}