using UnityEngine;

public interface IPatientDeathHandler
{
    void HandleDeath(PatientController patient, DeathCause cause = DeathCause.NaturalProgression, PlayerController actingPlayer = null);
}

public class PatientDeathHandler : IPatientDeathHandler
{
    private readonly IWarningPresenter _warnings;
    private readonly ICaseLifecycle _caseLifecycle;

    public PatientDeathHandler(IWarningPresenter warnings, ICaseLifecycle caseLifecycle)
    {
        _warnings = warnings;
        _caseLifecycle = caseLifecycle;
    }

    public void HandleDeath(PatientController patient, DeathCause cause = DeathCause.NaturalProgression, PlayerController actingPlayer = null)
    {
        Debug.Log($"[Death] {patient.name} has died. Cause: {cause}");
        var responsibleParty = actingPlayer != null ? actingPlayer : patient.AssignedPlayer;
        if (responsibleParty != null)
        {
            responsibleParty.GetComponent<PlayerStats>()?.ApplyDeathPenalty(cause);
            responsibleParty.GetComponent<PlayerDiagnosisLogic>()?.Clear();
            _warnings.ShowWarning($"{patient.name} has died. ({DescribeCause(cause)})");
        }
        else
        {
            Debug.LogWarning($"{patient.name} died with no attributable player — skipping malpractice scoring.");
        }
        _caseLifecycle.CloseCase(patient);
        Object.Destroy(patient.gameObject, 5f);
    }

    private static string DescribeCause(DeathCause cause) => cause switch
    {
        DeathCause.WrongTreatment => "inappropriate treatment given",
        DeathCause.AllergicReaction => "known allergen administered",
        DeathCause.Overdose => "overdose",
        DeathCause.DrugInteraction => "drug interaction",
        DeathCause.MissedSafetyPrecondition => "safety precondition ignored",
        DeathCause.UntreatedReaction => "adverse reaction left untreated",
        _ => "condition progressed untreated"
    };
}
