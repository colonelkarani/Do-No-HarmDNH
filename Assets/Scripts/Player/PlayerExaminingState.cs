public class ExaminingPatientState : IPlayerState
{
    private PatientExaminationView examView;

    public void EnterState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        controller.StopHorizontalMovement();

        // Get the patient we stored in the controller
        PatientController target = controller.currentPatientTarget;
        if (target == null) return;

        // Get the examination camera component (singleton or reference)
        examView = controller.patientExaminationView; // or FindFirstObjectByType<PatientExaminationView>()
        if (examView != null)
        {
            // Set the patient transform on the camera and spawn it
            examView.patientTransform = target.transform;
            examView.SpawnExamCamera();
        }
    }

    public void UpdateState(PlayerStateMachine stateMachine)
    {
        var controller = stateMachine.PlayerController;
        // Press the same examine button to exit
        if (controller.ExamineWasPressedThisFrame())
        {
            // Destroy camera and go back to idle
            if (examView != null)
                examView.DestroyExamCamera();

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
        // Safety: if we leave the state without destroying the camera, do it now
        if (examView != null && examView.activeSpawnedCamera != null)
            examView.DestroyExamCamera();

        stateMachine.PlayerController.currentPatientTarget = null;
    }
}