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

    }

    /// <summary>
    /// Called by the Bin to start the drop animation
    /// </summary>
  public void DropItem(GameObject itemToDrop, Vector3 dropLocation, Quaternion dropRotation, bool destroyAfterDrop)
{
    if (isDropping) return;
    StartCoroutine(DropSequence(itemToDrop, dropLocation, dropRotation, destroyAfterDrop));
}

private IEnumerator DropSequence(GameObject item, Vector3 targetPos, Quaternion targetRot, bool destroyAfter)
{
    isDropping = true;
    item.transform.SetParent(handIKTarget);
    item.transform.localPosition = Vector3.zero;
    item.SetActive(true);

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

    Vector3 startPos = handIKTarget.position;
    Quaternion startRot = item.transform.rotation;   // rotation at pickup, carried in while parented
    float trackTime = 0;
    while (trackTime < 1f)
    {
        trackTime += Time.deltaTime * toDropSpeed;
        handIKTarget.position = Vector3.Lerp(startPos, targetPos, trackTime);
        item.transform.rotation = Quaternion.Slerp(startRot, targetRot, trackTime);   // ← rotate in over the same travel
        UpdateHintPosition();
        yield return null;
    }

    item.transform.SetParent(null);
    item.transform.position = targetPos;
    item.transform.rotation = targetRot;   // ← snap exact on release, avoids any Slerp float-precision drift

    startPos = handIKTarget.position;
    trackTime = 0;
    while (trackTime < 1f)
    {
        trackTime += Time.deltaTime * toDropSpeed;
        handIKTarget.position = Vector3.Lerp(startPos, pocketAnchor.position, trackTime);
        UpdateHintPosition();
        yield return null;
    }

    blendTime = 0;
    while (blendTime < 1f)
    {
        blendTime += Time.deltaTime * blendSpeed;
        armConstraint.weight = Mathf.Lerp(1f, 0f, blendTime);
        yield return null;
    }

    if (destroyAfter)
        Destroy(item);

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