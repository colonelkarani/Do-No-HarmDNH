public class PatientActionUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;

        if (manager.patientActionPanel == null) return;

        manager.patientActionPanel.SetActive(true);
        manager.patientActionPanel.GetComponent<PatientActionUI>()
            ?.Show(manager.contextPatient, manager.contextPlayer);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}