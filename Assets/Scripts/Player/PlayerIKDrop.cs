using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerIKDrop : MonoBehaviour
{

// Making this a fucking singleton
    public static PlayerIKDrop Instance { get; private set; }

    [Header("IK Settings (Same as WorldItem)")]
    [SerializeField] private TwoBoneIKConstraint armConstraint; 
    [SerializeField] private Transform handIKTarget;           
    [SerializeField] private Transform handIKHint; 
    [SerializeField] private Transform shoulderBone; 
    [SerializeField] private Transform pocketAnchor;        

    // ADD — public read access so WorldItem can pull these instead of
    // dragging its own copies:
    public TwoBoneIKConstraint ArmConstraint => armConstraint;
    public Transform HandIKTarget => handIKTarget;
    public Transform HandIKHint => handIKHint;
    public Transform ShoulderBone => shoulderBone;
    public Transform PocketAnchor => pocketAnchor;   

    [Header("Animation Settings")]
    [SerializeField] private float toDropSpeed = 2.5f;
    [SerializeField] private float blendSpeed = 4f;        
    [SerializeField] private float elbowOutwardOffset = 0.3f;

    public float BlendSpeed => blendSpeed;
    public float ElbowOutwardOffset => elbowOutwardOffset;

    private bool isDropping = false;
    public bool IsDropping => isDropping;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);

        Debug.Log($"PlayerIKDrop.Awake ran on {gameObject.name}, Instance set: {Instance != null}");
    }

    /// <summary>
    /// Called by the Bin to start the drop animation
    /// </summary>
    public void DropItem(GameObject itemToDrop, Vector3 dropLocation, bool destroyAfterDrop)
    {
        if (isDropping) return;
        StartCoroutine(DropSequence(itemToDrop, dropLocation, destroyAfterDrop));
    }

    private IEnumerator DropSequence(GameObject item, Vector3 targetPos, bool destroyAfter)
    {
        isDropping = true;

        // 1. Take item out of pocket and attach to hand
        item.transform.SetParent(handIKTarget);
        item.transform.localPosition = Vector3.zero;
        item.SetActive(true); // Make it visible again

        // 2. Set hand to pocket position and blend IK to 1
        handIKTarget.position = pocketAnchor.position;
        UpdateHintPosition();

        float blendTime = 0;
        while (blendTime < 1f)
        {
            blendTime += Time.deltaTime * blendSpeed;
            armConstraint.weight = Mathf.Lerp(0f, 1f, blendTime);
            UpdateHintPosition();
            yield return null;
        }

        // 3. Move hand from pocket to the bin/drop location
        Vector3 startPos = handIKTarget.position;
        float trackTime = 0;
        while (trackTime < 1f)
        {
            trackTime += Time.deltaTime * toDropSpeed;
            handIKTarget.position = Vector3.Lerp(startPos, targetPos, trackTime);
            UpdateHintPosition();
            yield return null;
        }

        // 4. Let go of the item at the drop location
        item.transform.SetParent(null);
        item.transform.position = targetPos;

        // 5. Hand returns to pocket
        startPos = handIKTarget.position;
        trackTime = 0;
        while (trackTime < 1f)
        {
            trackTime += Time.deltaTime * toDropSpeed;
            handIKTarget.position = Vector3.Lerp(startPos, pocketAnchor.position, trackTime);
            UpdateHintPosition();
            yield return null;
        }

        // 6. Blend IK back to 0
        blendTime = 0;
        while (blendTime < 1f)
        {
            blendTime += Time.deltaTime * blendSpeed;
            armConstraint.weight = Mathf.Lerp(1f, 0f, blendTime);
            yield return null;
        }

        // 7. Destroy if it's a trash bin
        if (destroyAfter)
        {
            Destroy(item);
        }

        isDropping = false;
    }

    public void UpdateHintPosition()
    {
        if (shoulderBone == null || handIKTarget == null || handIKHint == null) return;

        Vector3 armVector = handIKTarget.position - shoulderBone.position;
        Vector3 midPoint = shoulderBone.position + (armVector * 0.5f);
        Vector3 elbowDirection = -shoulderBone.forward; 
        Vector3 outwardCorrection = shoulderBone.right * elbowOutwardOffset;
        handIKHint.position = midPoint + (elbowDirection * 0.5f) + outwardCorrection;
    }
}