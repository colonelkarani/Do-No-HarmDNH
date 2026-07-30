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
        // Safety checks
        if (inventory == null || ikDrop == null) return;
        if (!inventory.IsHoldingItem) return; // Hands are empty
        if (ikDrop.IsDropping) return;        // Already doing a drop animation

        // Calculate where the item should land (1 meter in front of the player)
        Vector3 dropPosition = transform.position + (transform.forward * dropDistance);
        dropPosition.y = transform.position.y; // Keep it on the ground level

        // 1. Take the item out of the pocket logically
        GameObject itemToDrop = inventory.RetrieveItem();

        // 2. Tell the IK system to animate dropping it. 
        // The 'false' at the end tells it NOT to destroy the item!
        ikDrop.DropItem(itemToDrop, dropPosition, false);
    }
}