using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class UseConsumable : MonoBehaviour, IServiceConsumer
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
    private IWarningPresenter _warnings;

    public void Inject(IGameServices services) => _warnings = services.Warnings;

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
            TryUseItem();
    }

    private void TryUseItem()
    {
        if (inventory == null || !inventory.IsHoldingItem) return;
        var selected = inventory.SelectedSlot;
        if (selected == null || selected.data == null)
        {
            _warnings?.ShowWarning("Select an item first.");
            return;
        }
        if (selected.data.isConsumable)
            StartCoroutine(ConsumeRoutine(selected));
        else
            _warnings?.ShowWarning("Can't use this item right now.");
    }

    private IEnumerator ConsumeRoutine(InventorySlot selected)
    {
        isUsing = true;
        GameObject itemObj = inventory.RetrieveSpecificItem(selected);
        if (itemObj != null && handBone != null)
        {
            itemObj.transform.SetParent(handBone);
            itemObj.transform.localPosition = Vector3.zero;
            itemObj.transform.localRotation = Quaternion.identity;
        }
        if (animator != null) animator.SetTrigger("Drink");
        yield return new WaitForSeconds(timeToReachMouth);
        if (itemObj != null)
        {
            Destroy(itemObj);
        }
        yield return new WaitForSeconds(totalAnimationDuration - timeToReachMouth);
        if (animator != null) animator.ResetTrigger("Drink");
        isUsing = false;
    }
}
