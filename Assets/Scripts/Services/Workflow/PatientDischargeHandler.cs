using UnityEngine;

public interface IPatientDischargeHandler
{
    void HandleDischarge(PatientController patient, StationType via);
}

public class PatientDischargeHandler : IPatientDischargeHandler
{
    private readonly IWarningPresenter _warnings;
    private readonly ICaseLifecycle _caseLifecycle;

    public PatientDischargeHandler(IWarningPresenter warnings, ICaseLifecycle caseLifecycle)
    {
        _warnings = warnings;
        _caseLifecycle = caseLifecycle;
    }

    public void HandleDischarge(PatientController patient, StationType via)
    {
        if (patient == null) return;
        var player = patient.AssignedPlayer;
        if (player != null)
        {
            var diagnosisLogic = player.GetComponent<PlayerDiagnosisLogic>();
            var stats = player.GetComponent<PlayerStats>();
            var score = _caseLifecycle.EvaluateDiagnosis(patient, diagnosisLogic, stats);
            string verb = via == StationType.Surgery ? "sent to surgery" : "discharged";
            _warnings.ShowWarning($"{patient.name} {verb}: {score.correctCount} correct, {score.missedCount} missed, {score.falsePositiveCount} incorrect.");
            diagnosisLogic?.Clear();
        }
        else
        {
            Debug.LogWarning($"{patient.name} reached {via} station with no assigned player — skipping diagnosis scoring.");
        }
        _caseLifecycle.CloseCase(patient);
        Object.Destroy(patient.gameObject);
    }
}
