public class ExamSystemSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;
        if (manager.examSystemSelectPanel == null) return;

        manager.examSystemSelectPanel.SetActive(true);
        manager.examSystemSelectPanel.GetComponent<ExamSystemSelectUI>()
            ?.Show(manager.contextPatient, manager);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}