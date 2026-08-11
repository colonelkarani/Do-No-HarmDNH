public class HistoryQuestionSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;
        if (manager.historyQuestionSelectPanel == null) return;

        manager.historyQuestionSelectPanel.SetActive(true);
        manager.historyQuestionSelectPanel.GetComponent<HistoryQuestionSelectUI>()
            ?.Show(manager.contextPatient, manager, manager.contextQuestionListTitle, manager.contextQuestionList);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}