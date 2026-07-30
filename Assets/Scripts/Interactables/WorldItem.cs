using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class WorldItem : MonoBehaviour, IInteractable
{
    [Header("Item Info")]
    public ItemData itemData; // Drag your ScriptableObject here

    [Header("IK Settings (Same as your old RedSphere script)")]
    [SerializeField] private TwoBoneIKConstraint armConstraint; 
    [SerializeField] private Transform handIKTarget;           
    [SerializeField] private Transform handIKHint; 
    [SerializeField] private Transform shoulderBone; 
    [SerializeField] private Transform pocketAnchor;           

    [Header("Animation & Timings")]
    [SerializeField] private Animator animator;
    [SerializeField] private float reachDuration = 0.5f;   
    [SerializeField] private float toPocketSpeed = 2.5f;
    [SerializeField] private float blendSpeed = 4f;        
    [SerializeField] private float elbowOutwardOffset = 0.3f;

    [SerializeField] private PlayerInventory playerInventory; 

    private bool isBeingPickedUp = false;


    public void Interact()
    {
        if (isBeingPickedUp) return;
        
        if (playerInventory == null) return;

         if (playerInventory.IsFull)
        {
             WarningUI.Instance.ShowWarning("Hands are full! Drop something first.");
            return;
        }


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

        // 2. Blend IK weight to 1
        float blendTime = 0;
        while (blendTime < 1f)
        {
            blendTime += Time.deltaTime * blendSpeed;
            armConstraint.weight = Mathf.Lerp(0f, 1f, blendTime);
            UpdateHintPosition();
            yield return null;
        }

        // 3. Parent object to hand target
        transform.SetParent(handIKTarget);
        transform.localPosition = Vector3.zero; 

        // 4. Drag hand back to pocket
        float trackTime = 0;
        Vector3 reachedItemPos = handIKTarget.position;
        while (trackTime < 1f)
        {
            trackTime += Time.deltaTime * toPocketSpeed;
            handIKTarget.position = Vector3.Lerp(reachedItemPos, pocketAnchor.position, trackTime);
            UpdateHintPosition();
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
            armConstraint.weight = Mathf.Lerp(1f, 0f, blendTime);
            yield return null;
        }

        
    }

    private void UpdateHintPosition()
    {
        if (shoulderBone == null || handIKTarget == null || handIKHint == null) return;

        Vector3 armVector = handIKTarget.position - shoulderBone.position;
        Vector3 midPoint = shoulderBone.position + (armVector * 0.5f);
        Vector3 elbowDirection = -shoulderBone.forward; 
        Vector3 outwardCorrection = shoulderBone.right * elbowOutwardOffset;
        handIKHint.position = midPoint + (elbowDirection * 0.5f) + outwardCorrection;
    }

    public string GetInteractPrompt()
    {
        string name = (itemData != null) ? itemData.itemName : "Item";
        return "Press E to Pick Up " + name;
    }
}