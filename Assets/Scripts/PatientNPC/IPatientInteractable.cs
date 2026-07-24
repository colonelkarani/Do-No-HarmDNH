using UnityEngine;

public class PatientInteract : MonoBehaviour, IInteractable
{
    public PatientController patientController;
    public void Interact()
    {
          if(patientController.stateMachine.CurrentState!= patientController.patientMovingState)
          {
            patientController.TransitionToState(patientController.patientMovingState);
    
            patientController.ApplyPatientMovement();
          }
    }


    public string GetInteractPrompt()
    {
        return "Press E to order patient";
    }
}
