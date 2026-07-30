using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class UseConsumable : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference useAction;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerInventory inventory;

    [Header("Animation & Hand")]
    [Tooltip("Drag your character's actual Right Hand bone here from the model hierarchy")]
    [SerializeField] private Transform handBone; 
    
    [Header("Timing")]
    [Tooltip("How many seconds into the animation does the hand reach the mouth?")]
    [SerializeField] private float timeToReachMouth = 0.5f; 
    [Tooltip("Total length of your Mixamo drinking animation")]
    [SerializeField] private float totalAnimationDuration = 1.5f; 

    private bool isUsing = false;

    private void OnEnable()
    {
        if (useAction != null) useAction.action.Enable();
    }

    private void OnDisable()
    {
        if (useAction != null) useAction.action.Disable();
    }

    private void Update()
    {
        if (useAction != null && useAction.action.WasPressedThisFrame() && !isUsing)
        {
            TryUseItem();
        }
    }

    private void TryUseItem()
    {
        if (inventory == null || !inventory.IsHoldingItem) return;

        ItemData item = inventory.PeekLastItem();

        if (item != null && item.isConsumable)
        {
            StartCoroutine(ConsumeRoutine());
        }
        else
        {
            if (WarningUI.Instance != null)
                WarningUI.Instance.ShowWarning("Can't use this item right now.");
        }
    }

    private IEnumerator ConsumeRoutine()
    {
        isUsing = true;

        // 1. Take the item out of the pocket logically
        GameObject itemObj = inventory.RetrieveItem();

        // 2. Glue the item to the actual animated hand bone
        if (itemObj != null && handBone != null)
        {
            itemObj.transform.SetParent(handBone);
            itemObj.transform.localPosition = Vector3.zero;
            itemObj.transform.localRotation = Quaternion.identity;
        }

        // 3. Play the Mixamo animation (which moves the hand+item to the mouth)
        if (animator != null)
            animator.SetTrigger("Drink");

        // 4. Wait for the hand to reach the mouth
        yield return new WaitForSeconds(timeToReachMouth);

        // 5. "Poof" - the item disappears (consumed!)
        if (itemObj != null)
        {
            Destroy(itemObj);
            // FUTURE: BurnoutMeter.Instance.ReduceBurnout(20f);
            Debug.Log("Item consumed!");
        }

        // 6. Wait for the rest of the animation to finish (bringing empty hand back down)
        yield return new WaitForSeconds(totalAnimationDuration - timeToReachMouth);

        // 7. Reset the animator
        if (animator != null)
            animator.ResetTrigger("Drink");

        isUsing = false;
    }
}