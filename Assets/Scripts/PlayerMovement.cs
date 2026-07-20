using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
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

    [Header("Interact")]
    [SerializeField] private float interactRadius = 2f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private TextMeshProUGUI InteractText;

    [Header("Animation")]
    [SerializeField] private Animator anim;



    private Rigidbody rb;
    private Vector2 moveInput;
    private Vector3 targetVelocity;
    private float jumpBufferCounter = -1f;
    private float currentSpeed;
    private bool isSitting = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        currentSpeed = moveSpeed;
    }

    private void OnEnable()
    {
        EnableAction(moveAction);
        EnableAction(jumpAction);
        EnableAction(interactAction);
	EnableAction(sitAction);
    }

    private void OnDisable()
    {
        DisableAction(moveAction);
        DisableAction(jumpAction);
        DisableAction(interactAction);
	DisableAction(sitAction);
    }

    private void Update()
    {
        ReadMovementInput();
    	HandleSit();      
 //       HandleJumpInput();
        UpdateInteractUI();
        HandleInteractInput();
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        ApplyMovement();
        ApplyRotation();
    }

    private void ReadMovementInput()
    {
        moveInput = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;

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

    private void ApplyRotation()
    {
        Vector3 flatMove = new Vector3(targetVelocity.x, 0f, targetVelocity.z);

        if (flatMove.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatMove.normalized, Vector3.up);
            Quaternion newRot = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
		rb.MoveRotation(newRot);       
 }
    }

    private void HandleJumpInput()
    {
        if (jumpAction != null && jumpAction.action.WasPressedThisFrame())
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;
    }

    private void ApplyMovement()
    {
        Vector3 vel = rb.linearVelocity;
        Vector3 newHorizontalVel = Vector3.MoveTowards(
            new Vector3(vel.x, 0f, vel.z),
            targetVelocity,
            acceleration * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector3(newHorizontalVel.x, vel.y, newHorizontalVel.z);
    }

    private void ApplyJump()
    {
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

private void UpdateInteractUI()
{
    if(InteractText==null)return;
    InteractText.text = "";
    Vector3 playerCentre= transform.position + Vector3.up;
    Collider[] interactableItems = Physics.OverlapSphere(playerCentre, interactRadius, interactableLayer);

    foreach(Collider col in interactableItems)
        {
            if(col!=null&&col.TryGetComponent(out IInteractable item))
                {
                    InteractText.text =item.GetInteractPrompt();
                    break;
                }
        }
}

private void HandleInteractInput()
{
    if (interactAction != null && interactAction.action.WasPressedThisFrame())
    {
        PerformInteraction();
    }
}

private void PerformInteraction()
{
    Vector3 sphereCenter = transform.position + Vector3.up;
    Collider[] hitColliders = Physics.OverlapSphere(sphereCenter, interactRadius, interactableLayer);

    foreach (Collider col in hitColliders)
    {
        if (col == null) continue;

        if (col.TryGetComponent(out IInteractable item))
        {
            item.Interact();
            return; 
        }
    }
}

//Sit Logic

private void HandleSit()
{
if(sitAction!=null&&sitAction.action.WasPressedThisFrame())Sit();
}


private void Sit()
{
if(anim!=null){
anim.SetBool("Sit", !isSitting);
isSitting = !isSitting;
}
}

// Animations
    private void UpdateAnimation()
    {
        if (anim != null)
            anim.SetFloat("Speed", moveInput.magnitude);
    }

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
