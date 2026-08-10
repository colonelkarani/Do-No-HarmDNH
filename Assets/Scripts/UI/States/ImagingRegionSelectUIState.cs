public class ImagingRegionSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;
        if (manager.imagingRegionSelectPanel == null ) return;

        manager.imagingRegionSelectPanel.SetActive(true);
        manager.imagingRegionSelectPanel.GetComponent<ImagingRegionSelectUI>()
            ?.Show(manager.contextPatient, manager);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}