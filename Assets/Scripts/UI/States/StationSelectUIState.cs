public class StationSelectUIState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;

        if (manager.stationSelectPanel == null) return;

        manager.stationSelectPanel.SetActive(true);
        manager.stationSelectPanel.GetComponent<StationSelectUI>()
            ?.Show(manager.contextPatient, manager.contextStations);
    }

    public void UpdateState(UIStateMachine stateMachine) { }
    public void ExitState(UIStateMachine stateMachine) { }
}