using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A world container that dispenses items (meds, consumables, kit) with finite per-item stock,
/// consistent with the Systemic Scarcity design pillar. Can be locked - today that's a plain
/// inspector bool, but Unlock()/Lock() are the seam a future progression system (reputation,
/// story flags, shift/day number, whatever you land on) hooks into without this class needing
/// to know or care what's driving it.
/// </summary>
public class Cupboard : MonoBehaviour, IInteractable
{
    [Header("Identity")]
    [Tooltip("e.g. 'Cardiac Cupboard', 'Controlled Drugs Cabinet'")]
    public string cupboardName = "Cupboard";

    [Header("Lock State")]
    [Tooltip("Simple bool for now - swap for a real progression check later. Use Lock()/Unlock() so other systems don't need to touch this field directly.")]
    [SerializeField] private bool isLocked = false;
    public bool IsLocked => isLocked;

    [Header("Contents")]
    public List<CupboardSlot> contents = new List<CupboardSlot>();

    [Header("Spawning")]
    [Tooltip("Where picked-up items appear before going into the player's pocket")]
    [SerializeField] private Transform itemSpawnPoint;

    [Header("UI")]
    [Tooltip("Drag your Canvas (which has the UIManager) here")]
    public UIManager uiManager;

    [SerializeField] private PlayerController playerController;

    public void Unlock() => isLocked = false;
    public void Lock() => isLocked = true;

    public void Interact()
    {
        if (isLocked)
        {
            WarningUI.Instance?.ShowWarning($"{cupboardName} is locked.");
            return;
        }

        if (playerController == null)
            playerController = FindFirstObjectByType<PlayerController>();
        if (playerController == null || uiManager == null) return;

        uiManager.OpenCupboard(this, playerController);
    }

    /// <summary>
    /// Called by CupboardFlowBuilder when the player picks a slot from the menu.
    /// </summary>
    public void TakeItem(CupboardSlot slot, PlayerInventory inventory)
    {
        if (slot == null || slot.item == null || inventory == null) return;
        if (!slot.HasStock) return;

        if (slot.currentStock > 0)
            slot.currentStock--;

        Vector3 spawnPos = itemSpawnPoint != null ? itemSpawnPoint.position : transform.position;
        Quaternion spawnRot = itemSpawnPoint != null ? itemSpawnPoint.rotation : transform.rotation;
        GameObject spawnedObj = Instantiate(slot.item.worldPrefab, spawnPos, spawnRot);
        inventory.StoreItem(slot.item, spawnedObj);
    }

    public string GetInteractPrompt()
    {
        return isLocked ? $"{cupboardName} (Locked)" : $"Press E to open {cupboardName}";
    }
}

[System.Serializable]
public class CupboardSlot
{
    public ItemData item;
    [Tooltip("-1 = unlimited stock (use sparingly - defeats Systemic Scarcity unless intentional, e.g. gloves). 0+ = finite, decrements on pickup.")]
    public int currentStock = 5;

    public bool HasStock => currentStock != 0;
}