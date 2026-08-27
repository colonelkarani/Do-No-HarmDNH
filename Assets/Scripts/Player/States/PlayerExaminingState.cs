// Requires PlayerController to expose `Services` - see
// PATCH_PlayerController.md in the root of this delivery for the exact
// (small) diff to apply to your existing PlayerController.cs.
public class ExaminingPatientState : IPlayerState
{
    public void EnterState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        controller.StopHorizontalMovement();
        controller.Services.Examination.BeginExamination(controller.currentPatientTarget.transform);
    }

    public void UpdateState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        if (controller.ExamineWasPressedThisFrame())
            stateMachine.ChangeState(controller.idleState);
    }

    public void FixedUpdateState(PlayerStateMachine stateMachine) =>
        stateMachine.PlayerController.StopHorizontalMovement();

    public void ExitState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        if (controller.currentPatientTarget != null)
            controller.Services.Examination.EndExamination(controller.currentPatientTarget.transform);
        controller.currentPatientTarget = null;
    }
}
