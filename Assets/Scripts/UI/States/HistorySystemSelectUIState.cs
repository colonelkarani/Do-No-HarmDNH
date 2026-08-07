public class HistorySystemSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;

        if (manager.historySystemSelectPanel == null) return;

        manager.historySystemSelectPanel.SetActive(true);
        manager.historySystemSelectPanel.GetComponent<HistorySystemSelectUI>()
            ?.Show(manager.contextPatient, manager);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}