// Notice: No FixedUpdateState here! UI doesn't need physics ticks.
public interface IUIState
{
    void EnterState(UIStateMachine stateMachine);
    void ExitState(UIStateMachine stateMachine);
    void UpdateState(UIStateMachine stateMachine);
}