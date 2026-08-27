using System.Collections.Generic;
using UnityEngine;

public class Cupboard : MonoBehaviour, IInteractable, IServiceConsumer
{
    [Header("Identity")]
    public string cupboardName = "Cupboard";
    [Header("Lock State")]
    [SerializeField] private bool isLocked = false;
    public bool IsLocked => isLocked;
    [Header("Contents")]
    public List<CupboardSlot> contents = new List<CupboardSlot>();
    [Header("Spawning")]
    [SerializeField] private Transform itemSpawnPoint;
    [Header("UI")]
    public UIManager uiManager;

    private IWarningPresenter _warnings;
    public void Inject(IGameServices services) => _warnings = services.Warnings;

    public void Unlock() => isLocked = false;
    public void Lock() => isLocked = true;

    public void Interact(PlayerController player)
    {
        if (isLocked) { _warnings?.ShowWarning($"{cupboardName} is locked."); return; }
        if (uiManager == null) return;
        uiManager.OpenCupboard(this, player);
    }

    public void TakeItem(CupboardSlot slot, PlayerInventory inventory)
    {
        if (slot == null || slot.item == null || inventory == null) return;
        if (!slot.HasStock) return;
        if (slot.currentStock > 0) slot.currentStock--;
        Vector3 spawnPos = itemSpawnPoint != null ? itemSpawnPoint.position : transform.position;
        Quaternion spawnRot = itemSpawnPoint != null ? itemSpawnPoint.rotation : transform.rotation;
        GameObject spawnedObj = Instantiate(slot.item.worldPrefab, spawnPos, spawnRot);
        inventory.StoreItem(slot.item, spawnedObj);
    }

    public string GetInteractPrompt(PlayerController player) =>
        isLocked ? $"{cupboardName} (Locked)" : $"Press E to open {cupboardName}";
}

[System.Serializable]
public class CupboardSlot
{
    public ItemData item;
    public int currentStock = 5;
    public bool HasStock => currentStock != 0;
}
