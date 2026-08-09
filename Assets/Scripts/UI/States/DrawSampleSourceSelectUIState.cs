public class DrawSampleSourceSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;
        if (manager.drawSampleSourceSelectPanel == null) return;

        manager.drawSampleSourceSelectPanel.SetActive(true);
        manager.drawSampleSourceSelectPanel.GetComponent<DrawSampleSourceSelectUI>()
            ?.Show(manager.contextPatient, manager.contextPlayerInventory, manager);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}