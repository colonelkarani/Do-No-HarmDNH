public class DrawSamplePanelSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;
        if (manager.drawSamplePanelSelectPanel == null || manager.globalLabPanelDatabase == null) return;

        manager.drawSamplePanelSelectPanel.SetActive(true);
        manager.drawSamplePanelSelectPanel.GetComponent<DrawSamplePanelSelectUI>()
            ?.Show(manager.contextPatient, manager.contextPlayerInventory, manager, manager.globalLabPanelDatabase, manager.contextSampleSource);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}