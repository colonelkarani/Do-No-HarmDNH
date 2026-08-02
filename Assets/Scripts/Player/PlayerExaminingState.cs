public class ExaminingPatientState : IPlayerState
{

    public void EnterState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        controller.StopHorizontalMovement();

        // Get the examination camera component (singleton or reference)
    controller.patientExaminationView.SpawnExamCamera(); // or FindFirstObjectByType<PatientExaminationView>()
      
    }

    public void UpdateState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        // Press the same examine button to exit
        if (controller.ExamineWasPressedThisFrame())
        {
            // Destroy camera and go back to idle
            controller.patientExaminationView.DestroyExamCamera();

            controller.currentPatientTarget = null; // clear target
            stateMachine.ChangeState(controller.idleState);
            return;
        }
    }

    public void FixedUpdateState(PlayerStateMachine stateMachine)
    {
        stateMachine.PlayerController.StopHorizontalMovement();
    }

    public void ExitState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;

         controller.patientExaminationView.DestroyExamCamera();

        stateMachine.PlayerController.currentPatientTarget = null;
    }
}