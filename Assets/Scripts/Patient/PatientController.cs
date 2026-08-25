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

    private PlayerController assignedPlayer;
    public PlayerController AssignedPlayer => assignedPlayer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = 0.03f;

        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;

        InitializeStageIndex();

        patientIdleState = new PatientIdleState();
        patientSittingState = new PatientSittingState();
        patientMovingState = new PatientMovingState();
        patientSleepingState = new PatientSleepingState();
        stateMachine = new PatientStateMachine();
        stateMachine.Initialize(this, patientMovingState);

         if (condition != null && condition.stages != null && condition.stages.Count > 0)
        currentStageIndex = Mathf.Clamp(condition.startingStageIndex, 0, condition.stages.Count - 1);

    }

private void OnDestroy()
{
    if (currentStation != null)
        currentStation.Release(this);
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


    public void StopPatientHorizontalMovement()
    {
        Vector3 vel = rb.linearVelocity;
        rb.linearVelocity = new Vector3(0, vel.y, 0);
    }

    public bool CheckIfPatientStopped()
    {
        if(!agent.pathPending&&agent.remainingDistance<=agent.stoppingDistance&&agent.velocity.sqrMagnitude < 0.001f){agent.isStopped=true ;return true;}else{return false;}
    }

    public void OrderToStation(HospitalStation hospitalStation, PlayerController player = null)
    {
        if (hospitalStation == null) { return; }
        if (!hospitalStation.TryReserve(this)) { /* unchanged */ return; }
        if (currentStation != null) { currentStation.Release(this); currentStation = null; }

        ClaimIfUnassigned(player);   // ← was: if (player != null) assignedPlayer = player;

        station = hospitalStation;
        agent.isStopped = false;
        agent.SetDestination(hospitalStation.TargetPosition);
        TransitionToState(patientMovingState);
    }

    public void TransitionToState(IPatientState newState)
    {
        if(stateMachine!=null&&newState!=null)
        {stateMachine.ChangeState(newState);}
    }


    // Runtime path — for patients spawned dynamically, whose condition/profile
    // aren't known until after Instantiate() returns (Awake() already ran by then).
    public void AssignCase(PatientCondition newCondition, PatientProfile newProfile)
    {
        condition = newCondition;
        profile = newProfile;
        InitializeStageIndex();
    }

    // First player to meaningfully interact with this patient becomes responsible for
// them — "whoever picked up the chart first." Every patient instance tracks its own
// owner independently; there's nothing global here, which is the actual requirement
// for multiplayer, not just an implementation detail.
public void ClaimIfUnassigned(PlayerController player)
{
    if (assignedPlayer == null && player != null)
        assignedPlayer = player;
}

// Explicit handoff hook — e.g. a future "transfer care" action. Nothing calls this
// yet, but it's the right seam to have in place before you need it.
public void ReassignTo(PlayerController player)
{
    assignedPlayer = player;
}

    private void InitializeStageIndex()
    {
        currentStageIndex = (condition != null && condition.stages != null && condition.stages.Count > 0)
            ? Mathf.Clamp(condition.startingStageIndex, 0, condition.stages.Count - 1)
            : 0;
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

    public void PlayStageEntryAnimation(string triggerName)
{
    if (anim == null || string.IsNullOrEmpty(triggerName)) return;
    anim.SetTrigger(triggerName);
}

public void SetStageSustainedAnimation(string boolName, bool value)
{
    if (anim == null || string.IsNullOrEmpty(boolName)) return;
    anim.SetBool(boolName, value);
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
