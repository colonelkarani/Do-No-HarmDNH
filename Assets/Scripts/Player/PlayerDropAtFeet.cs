using UnityEngine;
using UnityEngine.InputSystem;

public class DropAtFeet : MonoBehaviour
{
    [Header("Input")]
    [Tooltip("Assign your new Drop action here (e.g., mapped to the Q key)")]
    [SerializeField] private InputActionReference dropAction;

    [Header("Drop Settings")]
    [Tooltip("How far in front of the player the item will land")]
    [SerializeField] private float dropDistance = 1.0f; 

    // We will find these automatically on the Player
    private PlayerInventory inventory;
    private PlayerIKDrop ikDrop;

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
        ikDrop = GetComponent<PlayerIKDrop>();
    }

    private void OnEnable()
    {
        if (dropAction != null) dropAction.action.Enable();
    }

    private void OnDisable()
    {
        if (dropAction != null) dropAction.action.Disable();
    }

    private void Update()
    {
        // Check if the drop button was pressed this frame
        if (dropAction != null && dropAction.action.WasPressedThisFrame())
        {
            TryDropItem();
        }
    }

    private void TryDropItem()
    {
        if (inventory == null || ikDrop == null) return;
        if (!inventory.IsHoldingItem) return;
        if (ikDrop.IsDropping) return;

        var selected = inventory.SelectedSlot;
        if (selected == null)
        {
            WarningUI.Instance?.ShowWarning("Select an item first.");
            return;
        }

        Vector3 dropPosition = transform.position + (transform.forward * dropDistance);
        dropPosition.y = transform.position.y;

        GameObject itemToDrop = inventory.RetrieveSpecificItem(selected);
        if (itemToDrop != null)
            ikDrop.DropItem(itemToDrop, dropPosition, itemToDrop.transform.rotation, false);
    }
}