using UnityEngine;

public class DropZone : MonoBehaviour, IInteractable
{
    [Header("Drop Settings")]
    public Transform dropPoint;
    public bool destroyItemWhenDropped = true;

    [Header("Disposal Filter")]
    [Tooltip("Only items with this disposal method can go here. Leave as None to accept anything selected.")]
    public DisposalMethod acceptedDisposalMethod = DisposalMethod.None;

    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private PlayerIKDrop playerIKDrop;

    public void Interact()
    {
        if (playerInventory == null || playerIKDrop == null) return;
        if (playerIKDrop.IsDropping) return;

        InventorySlot selected = playerInventory.SelectedSlot;
        if (selected == null || selected.data == null)
        {
            WarningUI.Instance?.ShowWarning("Select an item from your pocket first.");
            return;
        }

        if (acceptedDisposalMethod != DisposalMethod.None && selected.data.disposalMethod != acceptedDisposalMethod)
        {
            WarningUI.Instance?.ShowWarning($"{selected.data.itemName} doesn't belong here.");
            return;
        }

        GameObject item = playerInventory.RetrieveSpecificItem(selected);
        playerIKDrop.DropItem(item, dropPoint.position, destroyItemWhenDropped);
    }

    public string GetInteractPrompt()
    {
        InventorySlot selected = playerInventory != null ? playerInventory.SelectedSlot : null;
        if (selected != null && selected.data != null)
        {
            string action = destroyItemWhenDropped ? "Throw away" : "Place";
            return $"Press E to {action} {selected.data.itemName}";
        }
        return "Select an item to dispose";
    }
}