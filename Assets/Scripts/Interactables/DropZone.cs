using UnityEngine;
using System.Collections.Generic;

public class DropZone : MonoBehaviour, IInteractable
{
    [Header("Drop Points")]
    [Tooltip("One entry per physical spot an item can be placed (e.g. each spot on a table).")]
    public List<DropZoneSlot> dropSlots = new List<DropZoneSlot>();
    public bool destroyItemWhenDropped = true;
    public bool hasInfinitySlots = false;

    [Header("Disposal Filter")]
    [Tooltip("Only items with this disposal method can go here. Leave as None to accept anything selected.")]
    public DisposalMethod acceptedDisposalMethod = DisposalMethod.None;


    public void Interact(PlayerController player)
    {
        var playerInventory = player.GetComponent<PlayerInventory>();
        var playerIKDrop = player.GetComponent<PlayerIKDrop>();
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

        DropZoneSlot freeSlot = dropSlots.Find(s => s.IsFree);
        if (freeSlot == null && !hasInfinitySlots)
        {
            WarningUI.Instance?.ShowWarning($"{name} is full.");
            return;
        }

        GameObject item = playerInventory.RetrieveSpecificItem(selected);

        // Reserve immediately (not after the IK animation finishes) so a second
        // rapid Interact() press before the drop animation completes picks a
        // different free slot instead of racing for the same one.
        freeSlot.occupant = item;

        if (!destroyItemWhenDropped)
        {
            // Tag the item so WorldItem knows to free this slot if it's ever picked back up.
            var tag = item.AddComponent<DropZoneSlotOccupant>();
            tag.zone = this;
            tag.slot = freeSlot;
        }

        playerIKDrop.DropItem(item, freeSlot.point.position, freeSlot.point.rotation, destroyItemWhenDropped);
    }

    public void ReleaseSlot(DropZoneSlot slot)
    {
        if (slot != null) slot.occupant = null;
    }

    public string GetInteractPrompt(PlayerController player)
    {
        var playerInventory = player.GetComponent<PlayerInventory>();
        InventorySlot selected = playerInventory != null ? playerInventory.SelectedSlot : null;
        if (selected == null || selected.data == null)
            return "Select an item to place";

        bool hasFreeSlot = dropSlots.Exists(s => s.IsFree);
        if (!hasFreeSlot)
            return $"{name} is full";

        string action = destroyItemWhenDropped ? "Throw away" : "Place";
        return $"Press E to {action} {selected.data.itemName}";
    }
}

[System.Serializable]
public class DropZoneSlot
{
    [Tooltip("Hand-placed anchor for this specific spot (e.g. one per position on a table).")]
    public Transform point;

    // Unity overrides == for destroyed objects, so a destroyed occupant still
    // reads as null here — slots free themselves automatically once
    // destroyItemWhenDropped = true items are destroyed by PlayerIKDrop.
    [HideInInspector] public GameObject occupant;

    public bool IsFree => point != null && occupant == null;
}