public class InvestigationsSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;
        if (manager.investigationsSelectPanel == null || manager.globalLabPanelDatabase == null) return;

        manager.investigationsSelectPanel.SetActive(true);
        manager.investigationsSelectPanel.GetComponent<InvestigationsSelectUI>()
            ?.Show(manager.contextPatient, manager.contextPlayerInventory, manager, manager.globalLabPanelDatabase);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}