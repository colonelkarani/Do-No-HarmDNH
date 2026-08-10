public class ImagingRequestSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;
        if (manager.imagingRequestSelectPanel == null || manager.globalImagingDatabase == null) return;

        manager.imagingRequestSelectPanel.SetActive(true);
        manager.imagingRequestSelectPanel.GetComponent<ImagingRequestSelectUI>()
            ?.Show(manager.contextPatient, manager, manager.globalImagingDatabase, manager.contextImagingModality, manager.contextImagingRegion);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}