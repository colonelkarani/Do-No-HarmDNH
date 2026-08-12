using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody),typeof(NavMeshAgent))]
public class PatientController : MonoBehaviour
{

    [Header("Animation")]
    [SerializeField] private Animator anim;

        [Header("Case Data")]
    public PatientCondition condition;
    public PatientProfile profile;
    public int currentStageIndex = 0;



    [HideInInspector] public HospitalStation station;
     [HideInInspector] public HospitalStation currentStation;
    [HideInInspector] public Rigidbody rb;
    
    //[SerializeField] private float Distance = 1;
   // public enum MovementDirection { forward,left,back,right}
    //public MovementDirection chosenDirection = MovementDirection.forward; 
    public NavMeshAgent agent;

    // [Header("Input")]
    // [SerializeField] private InputActionReference moveAction;


    public PatientStateMachine stateMachine;

    public PatientIdleState patientIdleState{get; private set;}
    public PatientSittingState patientSittingState{get; private set;}
    public PatientMovingState patientMovingState{get; private set;}
    public PatientSleepingState patientSleepingState{get; private set;}


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = 0.03f;

        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.isKinematic = true;

        patientIdleState = new PatientIdleState();
        patientSittingState = new PatientSittingState();
        patientMovingState = new PatientMovingState();
        patientSleepingState = new PatientSleepingState();
        stateMachine = new PatientStateMachine();
        stateMachine.Initialize(this, patientMovingState);
    }

private void OnDestroy()
{
    if (currentStation != null)
        currentStation.Release(this);
}
    private void OnEnable()
    {
      //  EnableAction(moveAction);
    }

    private void OnDisable()
    {
       // DisableAction(moveAction);
    }

    private void Update()
    {
        stateMachine.Tick();
    }

    private void FixedUpdate()
    {
        stateMachine.FixedTick();
    }

//ToolBox Methods

    public void ApplyPatientMovement()
    {
        //agent.isStopped = false;

        //Vector3 currentPosition = transform.position;
        //switch(chosenDirection)
        //{
           // case MovementDirection.forward:
           // agent.SetDestination(currentPosition+Vector3.forward*Distance);break;
           // case MovementDirection.back:
           // agent.SetDestination(currentPosition+Vector3.back*Distance);break;
           // case MovementDirection.left:
          //  agent.SetDestination(currentPosition+Vector3.left*Distance);break;
        //case MovementDirection.right:
          //  agent.SetDestination(currentPosition+Vector3.right*Distance);break;
        //}
        // foreach(Transform target in targetLocations)
        // {
        //     agent.SetDestination(target.transform.position);
        // }
    }

    public void StopPatientHorizontalMovement()
    {
        Vector3 vel = rb.linearVelocity;
        rb.linearVelocity = new Vector3(0, vel.y, 0);
    }

    public bool CheckIfPatientStopped()
    {
        if(!agent.pathPending&&agent.remainingDistance<=agent.stoppingDistance&&agent.velocity.sqrMagnitude < 0.001f){agent.isStopped=true ;return true;}else{return false;}
    }

    public void OrderToStation(HospitalStation hospitalStation)
    {
        if(hospitalStation == null){return ;}
        if (!hospitalStation.TryReserve(this))
        {
            Debug.Log($"{name}: {hospitalStation.name} is already occupied — staying put.");
            return;
        }
        if (currentStation != null)
        {
            currentStation.Release(this);
            currentStation = null;
        }
 

        station = hospitalStation;
        agent.isStopped = false;
        agent.SetDestination(hospitalStation.TargetPosition);

        TransitionToState(patientMovingState);

    }

    public void TransitionToState(IPatientState newState)
    {
        if(stateMachine!=null&&newState!=null)
        {stateMachine.ChangeState(newState);ApplyPatientMovement();}
    }
    // Animations

    public void UpdatePatientWalkSpeed()
    {
        if (anim != null)
            anim.SetFloat("Speed", agent.velocity.sqrMagnitude);
    }
    public bool SetPatientSitAnimation(bool sitting)
    {
        if(anim!=null){
            anim.SetBool("Sit", sitting);
            return true;}
        else return false;
    }
       public bool SetPatientSleepAnimation(bool sleeping)
    {
        if(anim!=null){
            anim.SetBool("Sleep", sleeping);
            return true;}
        else return false;
    }
    // Input Action References
    private void EnableAction(InputActionReference actionRef)
    {
        if(actionRef!=null)
        {actionRef.action.Enable();}
    }
    private void DisableAction(InputActionReference actionRef)
    {
        if(actionRef!=null)
        {actionRef.action.Disable();}
    }
    
// Medical Logic Here
public PatientStage CurrentStage
{
    get
    {
        if (condition == null || condition.stages == null ||
            currentStageIndex < 0 || currentStageIndex >= condition.stages.Count)
            return null;
        return condition.stages[currentStageIndex];
    }
}

}
