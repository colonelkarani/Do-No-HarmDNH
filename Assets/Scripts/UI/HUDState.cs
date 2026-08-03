using UnityEngine;
public class HUDState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        // Later, we will turn ON the pocket slots UI here
        Debug.Log("[UI] Entered HUD State (Walking around)");
    }

    public void UpdateState(UIStateMachine stateMachine)
    {
        // Mostly empty! We only listen for button clicks (handled by Unity UI directly)
    }

    public void ExitState(UIStateMachine stateMachine)
    {
        // Later, we will turn OFF the pocket slots UI here
        Debug.Log("[UI] Exited HUD State");
    }
}