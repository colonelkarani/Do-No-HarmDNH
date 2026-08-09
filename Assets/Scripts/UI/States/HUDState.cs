using UnityEngine;
public class HUDState : IUIState
{
    public void EnterState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;

        if (manager.CameraInputController != null)
            manager.CameraInputController.enabled = true;

        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        // Later, we will turn ON the pocket slots UI here
        Debug.Log("[UI] Entered HUD State (Walking around)");
    }

    public void UpdateState(UIStateMachine stateMachine)
    {
        // Mostly empty! We only listen for button clicks (handled by Unity UI directly)
    }

    public void ExitState(UIStateMachine stateMachine)
    {
        var manager = stateMachine.UIManager;

        if (manager.CameraInputController != null)
            manager.CameraInputController.enabled = false; 

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        // Later, we will turn OFF the pocket slots UI here
        Debug.Log("[UI] Exited HUD State");
    }
}