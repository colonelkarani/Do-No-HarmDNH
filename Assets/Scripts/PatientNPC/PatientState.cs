 public interface IPatientState
{
     void EnterState(PatientStateMachine state);
     void ExitState(PatientStateMachine state);
     void UpdateState(PatientStateMachine state);
     void FixedUpdateState(PatientStateMachine state);

}
