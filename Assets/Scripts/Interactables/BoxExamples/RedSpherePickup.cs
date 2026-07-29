using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class RedSpherePickup : MonoBehaviour, IInteractable
{
    [Header("IK Settings")]
    [SerializeField] private TwoBoneIKConstraint armConstraint; 
    [SerializeField] private Transform handIKTarget;           
    [SerializeField] private Transform handIKHint; // DRAG YOUR HINT OBJECT HERE
    [SerializeField] private Transform shoulderBone; // DRAG THE CHARACTER'S SHOULDER BONE HERE
    [SerializeField] private Transform pocketAnchor;           

    [Header("Animation & Timings")]
    [SerializeField] private Animator animator;
    [SerializeField] private float reachDuration = 0.5f;   
    [SerializeField] private float toPocketSpeed = 2.5f;
    [SerializeField] private float blendSpeed = 4f;        
    [SerializeField] private float elbowOutwardOffset = 0.3f; // Pushes elbow away from ribs

    private bool isBeingPickedUp = false;

    public void Interact()
    {
        if (isBeingPickedUp) return;
        StartCoroutine(PickupSequence());
    }

    private IEnumerator PickupSequence()
    {
        isBeingPickedUp = true;

        // 1. Instantly update targets to the object side before blending
        handIKTarget.position = transform.position;
        UpdateHintPosition();

        if (animator != null) animator.SetTrigger("Grab");
        yield return new WaitForSeconds(reachDuration);

        // 2. Blend IK weight to 1 while actively maintaining the Hint direction
        float blendTime = 0;
        while (blendTime < 1f)
        {
            blendTime += Time.deltaTime * blendSpeed;
            armConstraint.weight = Mathf.Lerp(0f, 1f, blendTime);
            
            // Constantly update the hint position during movement to prevent snapping
            UpdateHintPosition();
            yield return null;
        }

        // 3. Parent object to hand target
        transform.SetParent(handIKTarget);
        transform.localPosition = Vector3.zero; 

        // 4. Drag hand back to pocket while adjusting Hint dynamically
        float trackTime = 0;
        Vector3 reachedItemPos = handIKTarget.position;
        while (trackTime < 1f)
        {
            trackTime += Time.deltaTime * toPocketSpeed;
            handIKTarget.position = Vector3.Lerp(reachedItemPos, pocketAnchor.position, trackTime);
            
            UpdateHintPosition();
            yield return null;
        }

        // 5. Secure item in pocket
        transform.SetParent(pocketAnchor);
        transform.localPosition = Vector3.zero;

        // 6. Blend IK out
        blendTime = 0;
        while (blendTime < 1f)
        {
            blendTime += Time.deltaTime * blendSpeed;
            armConstraint.weight = Mathf.Lerp(1f, 0f, blendTime);
            yield return null;
        }

        isBeingPickedUp = false;
        Destroy(gameObject); 
    }

    /// <summary>
    /// Mathematical solution to calculate where the elbow should point 
    /// regardless of which side the object is located.
    /// </summary>
    private void UpdateHintPosition()
    {
        if (shoulderBone == null || handIKTarget == null || handIKHint == null) return;

        // Find the straight vector from shoulder to hand target
        Vector3 armVector = handIKTarget.position - shoulderBone.position;
        Vector3 midPoint = shoulderBone.position + (armVector * 0.5f);

        // Calculate a directional vector pushing backward from the chest/shoulder
        Vector3 elbowDirection = -shoulderBone.forward; 

        // Combine them to push the hint slightly outward so the arm doesn't clip the torso
        Vector3 outwardCorrection = shoulderBone.right * elbowOutwardOffset;

        // Apply final procedural position to the Hint
        handIKHint.position = midPoint + (elbowDirection * 0.5f) + outwardCorrection;
    }

    public string GetInteractPrompt()
    {
        return "Pick Up Red Sphere";
    }
}
