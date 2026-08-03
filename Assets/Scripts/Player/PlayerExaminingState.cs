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
            PatientExaminationView.Instance.EndExamination();
            controller.currentPatientTarget = null;
            stateMachine.ChangeState(controller.idleState);
        }
    }

    public void FixedUpdateState(PlayerStateMachine stateMachine) =>
        stateMachine.PlayerController.StopHorizontalMovement();

    public void ExitState(PlayerStateMachine stateMachine)
    {
        PatientExaminationView.Instance.EndExamination();
        stateMachine.PlayerController.currentPatientTarget = null;
    }
}