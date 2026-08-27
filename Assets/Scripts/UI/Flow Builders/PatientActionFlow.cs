using System.Collections.Generic;

public static class PatientActionFlow
{
    public static ListScreenRequest BuildRequest(PatientController patient, PlayerController player, UINavigator nav, UIManager uiManager, IGameServices services)
    {
        var interact = patient.GetComponent<PatientInteract>();
        var stations = interact != null ? interact.AvailableStations : new List<HospitalStation>();
        var inventory = player.GetComponent<PlayerInventory>();
        var diagnosisLogic = player.GetComponent<PlayerDiagnosisLogic>();
        var stats = player.GetComponent<PlayerStats>();

        var options = new List<ListOption>
        {
            new ListOption { Label = "History", OnSelected = () => nav.Push(ScreenIds.HistoryCategorySelect,
                HistoryFlowBuilder.BuildCategoryRequest(patient, nav, uiManager.globalHistoryDatabase, services)) },

            new ListOption { Label = "Examine (bedside)", OnSelected = () => { nav.CloseAll(); player.StartExaminingPatient(patient); } },

            new ListOption { Label = "Examination Chart", OnSelected = () => nav.Push(ScreenIds.ExamSystemSelect,
                ExamFlowBuilder.BuildSystemRequest(patient, inventory, nav, uiManager.globalExamDatabase, services)) },

            new ListOption { Label = "Draw Sample", OnSelected = () => nav.Push(ScreenIds.DrawSampleSourceSelect,
                DrawSampleFlowBuilder.BuildSourceRequest(patient, inventory, nav, uiManager.globalSampleKitDatabase, services)) },

            new ListOption { Label = "Send to Station", OnSelected = () => nav.Push(ScreenIds.StationSelect,
                BuildStationRequestWithClose(patient, stations, player, nav)) },

            new ListOption { Label = "Interventions", OnSelected = () => nav.Push(ScreenIds.InterventionGroupSelect,
                InterventionFlowBuilder.BuildGroupRequest(patient, inventory, uiManager.globalInterventionDatabase, uiManager.globalInteractionDatabase, nav, services)) },

            new ListOption { Label = "Bedside Tests", OnSelected = () => nav.Push(ScreenIds.BedsideTestList,
                BedsideTestFlowBuilder.BuildRequest(patient, inventory, uiManager.globalBedsideTestDatabase, services, nav)) },

            new ListOption { Label = "Add Differential", OnSelected = () => nav.Push(ScreenIds.DifferentialSystemSelect,
                DifferentialFlowBuilder.BuildSystemRequest(diagnosisLogic, nav, services)) },

            new ListOption { Label = "Working Differential List", OnSelected = () => nav.Push(ScreenIds.ActiveDifferentialsSelect,
                DifferentialFlowBuilder.BuildActiveDifferentialsRequest(diagnosisLogic, nav, services)) },

            new ListOption { Label = "Submit Diagnosis / Discharge", OnSelected = () =>
            {
                var score = services.CaseLifecycle.EvaluateDiagnosis(patient, diagnosisLogic, stats);
                services.Warnings.ShowWarning($"Diagnosis submitted: {score.correctCount} correct, {score.missedCount} missed, {score.falsePositiveCount} incorrect.");
                diagnosisLogic.Clear();
                services.CaseLifecycle.CloseCase(patient);
                nav.CloseAll();
            }}
        };
        return new ListScreenRequest { Title = $"Actions for {patient.name}", Options = options };
    }

    private static ListScreenRequest BuildStationRequestWithClose(PatientController patient, List<HospitalStation> stations, PlayerController player, UINavigator nav)
    {
        var request = StationFlowBuilder.BuildRequest(patient, stations, player);
        foreach (var option in request.Options)
        {
            var originalAction = option.OnSelected;
            option.OnSelected = () => { originalAction?.Invoke(); nav.CloseAll(); };
        }
        return request;
    }
}
