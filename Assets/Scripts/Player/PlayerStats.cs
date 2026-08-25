using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Career Stats")]
    public int reputation = 100;
    public int burnout = 0;

    public event System.Action OnStatsChanged;

    public void ApplyPenalty(int reputationDelta, int burnoutDelta)
    {
        reputation += reputationDelta;
        burnout = Mathf.Max(0, burnout + burnoutDelta);
        OnStatsChanged?.Invoke();
    }
    public void ApplyDeathPenalty(DeathCause cause)
{
    var (repDelta, burnoutDelta) = GetDeathPenalty(cause);
    ApplyPenalty(repDelta, burnoutDelta);
}

// Starting values — tune freely, this is the one place that needs touching to rebalance.
// Natural progression is deliberately the lightest: it's a burnout hit (you lost a patient),
// not a reputation hit (nothing points to it being your specific error).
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