public class ExamTypeSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;
        if (manager.examTypeSelectPanel == null) return;

        manager.examTypeSelectPanel.SetActive(true);
        manager.examTypeSelectPanel.GetComponent<ExamTypeSelectUI>()
            ?.Show(manager.contextPatient, manager, manager.contextSystem);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}