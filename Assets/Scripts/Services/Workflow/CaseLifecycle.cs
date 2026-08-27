using System;
using System.Collections.Generic;

public interface ICaseLifecycle
{
    event Action<PatientCondition> OnCaseClosed;
    CaseLifecycle.DiagnosisScore EvaluateDiagnosis(PatientController patient, PlayerDiagnosisLogic diagnosisLogic, PlayerStats stats);
    void CloseCase(PatientController patient);
}

// Replaces the old static CaseOutcomeHandler, including its static event -
// that event is now an instance event on this object, so subscribers
// (PatientSpawner) subscribe to services.CaseLifecycle.OnCaseClosed instead
// of a process-wide static.
public class CaseLifecycle : ICaseLifecycle
{
    public struct DiagnosisScore
    {
        public int correctCount;
        public int missedCount;
        public int falsePositiveCount;
    }

    public event Action<PatientCondition> OnCaseClosed;

    private readonly IPlayerLabOrders _labOrders;
    private readonly IPlayerInterventionHistory _interventionHistory;
    private readonly IPlayerLabResults _labResults;
    private readonly IPlayerImagingResults _imagingResults;
    private readonly IPlayerTabletHistory _tabletHistory;
    private readonly IPlayerTabletExam _tabletExam;
    private readonly IPlayerBedsideResults _bedsideResults;

    public CaseLifecycle(
        IPlayerLabOrders labOrders, IPlayerInterventionHistory interventionHistory,
        IPlayerLabResults labResults, IPlayerImagingResults imagingResults,
        IPlayerTabletHistory tabletHistory, IPlayerTabletExam tabletExam,
        IPlayerBedsideResults bedsideResults)
    {
        _labOrders = labOrders;
        _interventionHistory = interventionHistory;
        _labResults = labResults;
        _imagingResults = imagingResults;
        _tabletHistory = tabletHistory;
        _tabletExam = tabletExam;
        _bedsideResults = bedsideResults;
    }

    public DiagnosisScore EvaluateDiagnosis(PatientController patient, PlayerDiagnosisLogic diagnosisLogic, PlayerStats stats)
    {
        var score = new DiagnosisScore();
        if (patient.condition == null || diagnosisLogic == null) return score;

        List<DifferentialData> trueSet = patient.condition.trueDiagnoses;
        List<DifferentialData> pickedSet = diagnosisLogic.activeDifferentials.ConvertAll(w => w.data);

        foreach (var trueDiff in trueSet)
        {
            if (pickedSet.Contains(trueDiff)) score.correctCount++;
            else score.missedCount++;
        }
        foreach (var picked in pickedSet)
        {
            if (!trueSet.Contains(picked)) score.falsePositiveCount++;
        }

        int reputationDelta = (score.correctCount * 5) - (score.missedCount * 10) - (score.falsePositiveCount * 5);
        stats?.ApplyPenalty(reputationDelta, 0);
        return score;
    }

    public void CloseCase(PatientController patient)
    {
        PatientCondition endedCondition = patient.condition;

        _labOrders.ClearForPatient(patient);
        _interventionHistory.ClearForPatient(patient);
        _labResults.ClearForPatient(patient);
        _imagingResults.ClearForPatient(patient);
        _tabletHistory.ClearForPatient(patient);
        _tabletExam.ClearForPatient(patient);
        _bedsideResults.ClearForPatient(patient); // NOTE: original CaseOutcomeHandler never cleared bedside results - fixed here

        if (patient.currentStation != null)
            patient.currentStation.Release(patient);

        OnCaseClosed?.Invoke(endedCondition);
    }
}
