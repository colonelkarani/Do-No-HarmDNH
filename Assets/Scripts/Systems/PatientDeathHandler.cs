using UnityEngine;

public static class PatientDeathHandler
{
    public static void HandleDeath(PatientController patient, DeathCause cause = DeathCause.NaturalProgression, PlayerController actingPlayer = null)
    {
        Debug.Log($"[Death] {patient.name} has died. Cause: {cause}");

        // Traceable cause → the player who directly caused it. Untraceable (natural
        // progression, untreated reaction) → whoever's responsible for this patient's care.
        var responsibleParty = actingPlayer != null ? actingPlayer : patient.AssignedPlayer;

        if (responsibleParty != null)
        {
            responsibleParty.GetComponent<PlayerStats>()?.ApplyDeathPenalty(cause);
            responsibleParty.GetComponent<PlayerDiagnosisLogic>()?.Clear();
            WarningUI.Instance?.ShowWarning($"{patient.name} has died. ({DescribeCause(cause)})");
        }
        else
        {
            Debug.LogWarning($"{patient.name} died with no attributable player — skipping malpractice scoring.");
        }

        CaseOutcomeHandler.CloseCase(patient);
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