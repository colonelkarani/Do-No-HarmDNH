using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float currentSpeed;
    [SerializeField] private float sprintMultiplier = 2f;
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float rotationSpeed = 8f;
    [SerializeField] private Transform cameraTransform;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.25f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float jumpBufferTime = 0.15f;

    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference interactAction;
	[SerializeField] private InputActionReference sitAction;	
	[SerializeField] private InputActionReference examineAction;	
	[SerializeField] private InputActionReference sprintAction;	

    [Header("Interact")]
    public float interactRadius = 2f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private TextMeshProUGUI InteractText;

    [Header("Animation")]
    [SerializeField] private Animator anim;

    [Header("Patient Examination")]
    public PatientExaminationView patientExaminationView;
    [Header("UI Link")]
    [SerializeField] private UIManager uiManager;

    public IGameServices Services { get; private set; }
    public void Inject(IGameServices services) => Services = services;



    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Vector2 moveInput;
    [HideInInspector] public Vector3 targetVelocity;
    [HideInInspector] public float jumpBufferCounter = -1f;
    [HideInInspector] public bool isSprinting;

    private readonly Collider[] interactBuffer = new Collider[8];
    private IInteractable cachedInteractable; // avoids querying twice per frame
    
    [HideInInspector]public PatientController currentPatientTarget;
   
    private PlayerStateMachine stateMachine;

    public IdleState idleState{get; private set;}
    public SittingState sittingState{get; private set;}
    public MovingState movingState{get; private set;}
    public WashingHandsState washingHandsState{get; private set;}
    public ExaminingPatientState examiningPatientState{get; private set;}


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        currentSpeed = moveSpeed;
        idleState = new IdleState();
        sittingState = new SittingState();
        movingState = new MovingState();
        washingHandsState = new WashingHandsState();
        examiningPatientState = new ExaminingPatientState();
        stateMachine = new PlayerStateMachine();
        stateMachine.Initialize(this, idleState);
    }

    private void OnEnable()
    {
        EnableAction(moveAction);
        EnableAction(jumpAction);
        EnableAction(interactAction);
    	EnableAction(sitAction);
    	EnableAction(examineAction);
    	EnableAction(sprintAction);
    }

    private void OnDisable()
    {
        DisableAction(moveAction);
        DisableAction(jumpAction);
        DisableAction(interactAction);
	    DisableAction(sitAction);
	    DisableAction(examineAction);
	    DisableAction(sprintAction);
    }

    private void Update()
    {
        ReadMovementInput();
        UpdateInteractUI();
        stateMachine.Tick();
    }

    private void FixedUpdate()
    {
        stateMachine.FixedTick();
    }


//ToolBox Methods

    public void ReadMovementInput()
    {
        moveInput = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;

        isSprinting = sprintAction!=null && sprintAction.action.IsPressed() &&moveInput.sqrMagnitude > 0.01f;
        currentSpeed = isSprinting ? moveSpeed * sprintMultiplier : moveSpeed;


        Vector3 inputDir = new Vector3(moveInput.x, 0f, moveInput.y);

        if (cameraTransform != null && inputDir.sqrMagnitude > 0.001f)
        {
            Vector3 camForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            Vector3 camRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
            inputDir = camForward * moveInput.y + camRight * moveInput.x;
            inputDir.y = 0f;
        }

        if (inputDir.sqrMagnitude > 1f)
            inputDir.Normalize();

        targetVelocity = inputDir * currentSpeed;
    }

    public void ApplyRotation()
    {
        Vector3 flatMove = new Vector3(targetVelocity.x, 0f, targetVelocity.z);

        if (flatMove.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatMove.normalized, Vector3.up);
            Quaternion newRot = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);
		rb.MoveRotation(newRot);       
        }
    }

    public void StopHorizontalMovement()
    {
        Vector3 vel = rb.linearVelocity;
        rb.linearVelocity = new Vector3(0, vel.y, 0);
    }

    private void HandleJumpInput()
    {
        if (jumpAction != null && jumpAction.action.WasPressedThisFrame())
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.fixedDeltaTime;
    }

    public void ApplyMovement()
    {
        Vector3 vel = rb.linearVelocity;
        Vector3 newHorizontalVel = Vector3.MoveTowards(
            new Vector3(vel.x, 0f, vel.z),
            targetVelocity,
            acceleration * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector3(newHorizontalVel.x, vel.y, newHorizontalVel.z);
    }

    public void ApplyJump()
    {   
        HandleJumpInput();
        bool grounded = groundCheck != null &&
                        Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);

        if (jumpBufferCounter > 0f && grounded)
        {
            Vector3 v = rb.linearVelocity;
            rb.linearVelocity = new Vector3(v.x, 0f, v.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpBufferCounter = -1f;
        }
    }

    public void UpdateInteractUI()
    {
        cachedInteractable = null;
        if (InteractText != null) InteractText.text = "";

        Vector3 playerCentre = transform.position + Vector3.up;
        int count = Physics.OverlapSphereNonAlloc(playerCentre, interactRadius, interactBuffer, interactableLayer);

        float closestDistSqr = float.MaxValue;
        IInteractable closestInteractable = null;

        for (int i = 0; i < count; i++)
        {
            if (interactBuffer[i] == null) continue;
            if (!interactBuffer[i].TryGetComponent(out IInteractable item)) continue;

            float distSqr = (interactBuffer[i].transform.position - playerCentre).sqrMagnitude;
            if (distSqr < closestDistSqr)
            {
                closestDistSqr = distSqr;
                closestInteractable = item;
            }
        }

        cachedInteractable = closestInteractable;
        if (cachedInteractable != null && InteractText != null)
            InteractText.text = cachedInteractable.GetInteractPrompt(this);
    }

    public bool SitWasPressedThisFrame()
    {
        return sitAction!=null&&sitAction.action.WasPressedThisFrame();
    }

    public bool InteractWasPressedThisFrame()
    {
    return interactAction != null && interactAction.action.WasPressedThisFrame();
    }

    public bool ExamineWasPressedThisFrame()
    {
    return examineAction != null && examineAction.action.WasPressedThisFrame();
    }

   public void PerformInteraction()
    {
        cachedInteractable?.Interact(this);
    }

    public void TransitionToState(IPlayerState newState)
    {
        if(stateMachine!=null&&newState!=null)
        {stateMachine.ChangeState(newState);}
    }


public void StartExaminingPatient(PatientController patient)
{
    currentPatientTarget = patient;
    // Transition to the examining state (it will use currentExamTarget)
    TransitionToState(examiningPatientState);
}
// Animations

    public void UpdateWalkSpeed()
    {
        if (anim != null)
            anim.SetFloat("Speed", moveInput.magnitude);
            anim.SetBool("Sprint", isSprinting);
    }
    public bool SetSitAnimation(bool sitting)
    {
        if(anim!=null){
            anim.SetBool("Sit", sitting);
            return true;}
        else return false;
    }
     public void SetWashHandsAnimation(bool washing)
    {
        if(anim!=null){
            anim.SetBool("WashHands", washing);
        }
    }


//Input Action References
    private void EnableAction(InputActionReference actionRef)
    {
        if (actionRef != null)
            actionRef.action.Enable();
    }

    private void DisableAction(InputActionReference actionRef)
    {
        if (actionRef != null)
            actionRef.action.Disable();
    }

// Gizmos
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + Vector3.up, interactRadius);
    }
}
