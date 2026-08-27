using System.Collections.Generic;
using UnityEngine;

public class DropZone : MonoBehaviour, IInteractable, IServiceConsumer
{
    [Header("Drop Points")]
    public List<DropZoneSlot> dropSlots = new List<DropZoneSlot>();
    public bool destroyItemWhenDropped = true;
    public bool hasInfinitySlots = false;
    [Header("Disposal Filter")]
    public DisposalMethod acceptedDisposalMethod = DisposalMethod.None;

    private IWarningPresenter _warnings;
    public void Inject(IGameServices services) => _warnings = services.Warnings;

    public void Interact(PlayerController player)
    {
        var playerInventory = player.GetComponent<PlayerInventory>();
        var playerIKDrop = player.GetComponent<PlayerIKDrop>();
        if (playerInventory == null || playerIKDrop == null) return;
        if (playerIKDrop.IsDropping) return;

        InventorySlot selected = playerInventory.SelectedSlot;
        if (selected == null || selected.data == null)
        {
            _warnings?.ShowWarning("Select an item from your pocket first.");
            return;
        }
        if (acceptedDisposalMethod != DisposalMethod.None && selected.data.disposalMethod != acceptedDisposalMethod)
        {
            _warnings?.ShowWarning($"{selected.data.itemName} doesn't belong here.");
            return;
        }
        DropZoneSlot freeSlot = dropSlots.Find(s => s.IsFree);
        if (freeSlot == null && !hasInfinitySlots)
        {
            _warnings?.ShowWarning($"{name} is full.");
            return;
        }
        GameObject item = playerInventory.RetrieveSpecificItem(selected);
        freeSlot.occupant = item;
        if (!destroyItemWhenDropped)
        {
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
        if (selected == null || selected.data == null) return "Select an item to place";
        bool hasFreeSlot = dropSlots.Exists(s => s.IsFree);
        if (!hasFreeSlot) return $"{name} is full";
        string action = destroyItemWhenDropped ? "Throw away" : "Place";
        return $"Press E to {action} {selected.data.itemName}";
    }
}

[System.Serializable]
public class DropZoneSlot
{
    public Transform point;
    [HideInInspector] public GameObject occupant;
    public bool IsFree => point != null && occupant == null;
}
