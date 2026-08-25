using UnityEngine;

public static class PatientDeathHandler
{
    public static void HandleDeath(PatientController patient, DeathCause cause = DeathCause.NaturalProgression)
    {
        Debug.Log($"[Death] {patient.name} has died. Cause: {cause}");

        var player = patient.AssignedPlayer;
        if (player != null)
        {
            player.GetComponent<PlayerStats>()?.ApplyDeathPenalty(cause);
            player.GetComponent<PlayerDiagnosisLogic>()?.Clear();
            WarningUI.Instance?.ShowWarning($"{patient.name} has died. ({DescribeCause(cause)})");
        }
        else
        {
            Debug.LogWarning($"{patient.name} died with no assigned player — skipping malpractice scoring.");
        }

        CaseOutcomeHandler.CloseCase(patient);

        // Delayed so the stage's entryAnimationTrigger (e.g. "Flatline") has time to play
        // before the GameObject disappears — see the earlier animation-hook fix.
        Object.Destroy(patient.gameObject, 5f);
    }

    private static string DescribeCause(DeathCause cause) => cause switch
    {
        DeathCause.WrongTreatment           => "inappropriate treatment given",
        DeathCause.AllergicReaction         => "known allergen administered",
        DeathCause.Overdose                 => "overdose",
        DeathCause.DrugInteraction          => "drug interaction",
        DeathCause.MissedSafetyPrecondition => "safety precondition ignored",
        DeathCause.UntreatedReaction        => "adverse reaction left untreated",
        _                                   => "condition progressed untreated"
    };
}