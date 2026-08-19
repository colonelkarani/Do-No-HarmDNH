using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class WorldItem : MonoBehaviour, IInteractable
{
    [Header("Item Info")]
    public ItemData itemData; // Drag your ScriptableObject here

    // [Header("IK Settings (Same as your old RedSphere script)")]
    // [SerializeField] private TwoBoneIKConstraint armConstraint; 
    // [SerializeField] private Transform handIKTarget;           
    // [SerializeField] private Transform handIKHint; 
    // [SerializeField] private Transform shoulderBone; 
    // [SerializeField] private Transform pocketAnchor;           

    [Header("Animation & Timings")]
    [SerializeField] private float reachDuration = 0.5f;   
    [SerializeField] private float toPocketSpeed = 2.5f;
    [SerializeField] private float blendSpeed = 4f;        
    // [SerializeField] private float elbowOutwardOffset = 0.3f;


    private bool isBeingPickedUp = false;

    private PlayerIKDrop rig;
    private PlayerInventory playerInventory;
    private Animator playerAnimator;

    private void Start()
{
    rig = PlayerIKDrop.Instance;

    if (rig == null)
    {
        Debug.LogError($"{name}: PlayerIKDrop.Instance is null. Is PlayerIKDrop attached and active in the scene?");
        return;
    }

    playerInventory = rig.GetComponent<PlayerInventory>();
    playerAnimator = rig.GetComponent<Animator>();

    if (playerInventory == null)
        Debug.LogError($"{name}: PlayerInventory component not found on the same GameObject as PlayerIKDrop.");
}


    public void Interact()
    {
        if (isBeingPickedUp) return;
        if (rig == null || playerInventory == null) return;

        if (playerInventory.IsFull)
        {
            WarningUI.Instance.ShowWarning("Hands are full! Drop something first.");
            return;
        }

        var occupantTag = GetComponent<DropZoneSlotOccupant>();
        if (occupantTag != null)
        {
            occupantTag.zone.ReleaseSlot(occupantTag.slot);
            Destroy(occupantTag);
        }

        StartCoroutine(PickupSequence());
    }

    private IEnumerator PickupSequence()
    {
        isBeingPickedUp = true;

        // 1. Instantly update targets to the object side before blending
        rig.HandIKTarget.position = transform.position;
        rig.UpdateHintPosition();

        if (playerAnimator != null) playerAnimator.SetTrigger("Grab");
        yield return new WaitForSeconds(reachDuration);

        // 2. Blend IK weight to 1
        float blendTime = 0;
        while (blendTime < 1f)
        {
            blendTime += Time.deltaTime * blendSpeed;
            rig.ArmConstraint.weight = Mathf.Lerp(0f, 1f, blendTime);
            rig.UpdateHintPosition();
            yield return null;
        }

        // 3. Parent object to hand target
        transform.SetParent(rig.HandIKTarget);
        transform.localPosition = Vector3.zero; 

        // 4. Drag hand back to pocket
        float trackTime = 0;
        Vector3 reachedItemPos = rig.HandIKTarget.position;
        while (trackTime < 1f)
        {
            trackTime += Time.deltaTime * toPocketSpeed;
            rig.HandIKTarget.position = Vector3.Lerp(reachedItemPos, rig.PocketAnchor.position, trackTime);
            rig.UpdateHintPosition();
            yield return null;
        }

        isBeingPickedUp = false;


        // ==========================================
        // 5. THE ONLY PART THAT CHANGED:
        // Instead of Destroy(gameObject), we store it!
        // ==========================================
        if (itemData != null)
        {
            playerInventory.StoreItem(itemData, this.gameObject);
        }
        else
        {
            ItemData fallback = ScriptableObject.CreateInstance<ItemData>();
            fallback.itemName = "Unknown";
            playerInventory.StoreItem(fallback, this.gameObject);
        }

        // 6. Blend IK out
        blendTime = 0;
        while (blendTime < 1f)
        {
            blendTime += Time.deltaTime * blendSpeed;
            rig.ArmConstraint.weight = Mathf.Lerp(1f, 0f, blendTime);
            yield return null;
        }

        
    }


    public string GetInteractPrompt()
    {
        string name = (itemData != null) ? itemData.itemName : "Item";
        return "Press E to Pick Up " + name;
    }
}