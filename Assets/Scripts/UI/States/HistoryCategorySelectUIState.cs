public class HistoryCategorySelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;
        if (manager.historyCategorySelectPanel == null) return;

        manager.historyCategorySelectPanel.SetActive(true);
        manager.historyCategorySelectPanel.GetComponent<HistoryCategorySelectUI>()
            ?.Show(manager.contextPatient, manager);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}