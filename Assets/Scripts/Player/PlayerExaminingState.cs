public class ExaminingPatientState : IPlayerState
{
    public void EnterState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        controller.StopHorizontalMovement();
        PatientExaminationView.Instance.BeginExamination(controller.currentPatientTarget.transform);
    }

    public void UpdateState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        if (controller.ExamineWasPressedThisFrame())
        {
            stateMachine.ChangeState(controller.idleState); // ExitState handles all cleanup below
        }
    }

    public void FixedUpdateState(PlayerStateMachine stateMachine) =>
        stateMachine.PlayerController.StopHorizontalMovement();

    public void ExitState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        if (controller.currentPatientTarget != null)
            PatientExaminationView.Instance.EndExamination(controller.currentPatientTarget.transform);
        controller.currentPatientTarget = null;
    }
}