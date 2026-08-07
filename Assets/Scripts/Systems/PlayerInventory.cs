using UnityEngine;
using System.Collections.Generic;



public class PlayerInventory : MonoBehaviour
{
    [Header("Capacity")]
    [Tooltip("Maximum number of items the doctor can hold")]
    public int maxSlots = 3; 

    [Header("Anchors")]
    public Transform pocketAnchor;

    public List<InventorySlot> items = new List<InventorySlot>();

    public event System.Action OnInventoryChanged;

    // CHANGED: Checks if the list has anything in it
    public bool IsHoldingItem => items.Count > 0;

      public bool IsFull => items.Count >= maxSlots;

    /// <summary>
    /// Adds an item to the list
    /// </summary>
    public void StoreItem(ItemData data, GameObject worldObject)
    {
         if (IsFull)
        {
            Debug.LogWarning("Pocket is full! Cannot store " + data.itemName);
            return; 
        }
        InventorySlot newSlot = new InventorySlot
        {
            data = data,
            worldObject = worldObject,
            currentState = ItemState.Unused,
            remainingUses =data.maxUses
        };

        items.Add(newSlot); // Add to the list!

        // Tuck the object into the pocket anchor and hide it
        worldObject.transform.SetParent(pocketAnchor);
        worldObject.transform.localPosition = Vector3.zero;
        worldObject.SetActive(false);

        Debug.Log($"Picked up: {data.itemName}. Pocket now has {items.Count} item(s).");
        OnInventoryChanged?.Invoke();
    }

    /// <summary>
    /// Removes the LAST item you picked up from the list
    /// </summary>
    public GameObject RetrieveItem()
    {
        if (!IsHoldingItem) return null;

        // Get the last item in the list (the most recently picked up one)
        int lastIndex = items.Count - 1;
        InventorySlot slotToDrop = items[lastIndex];
        
        // Remove it from the list
        items.RemoveAt(lastIndex);

        GameObject obj = slotToDrop.worldObject;

        // Take it out of the pocket and make it visible again
        obj.transform.SetParent(null);
        obj.SetActive(true);

        OnInventoryChanged?.Invoke();
    
        Debug.Log($"Retrieved: {slotToDrop.data.itemName}. Pocket now has {items.Count} item(s).");
        return obj;
    }

    /// <summary>
    /// NEW: A helper so the Bin knows what text to show
    /// </summary>
    public string GetLastItemName()
    {
        if (!IsHoldingItem) return "";
        return items[items.Count - 1].data.itemName;
    }

     /// <summary>
    /// Peeks at the last item added without removing it
    /// </summary>
    public ItemData PeekLastItem()
    {
        if (!IsHoldingItem) return null;
        return items[items.Count - 1].data;
    }
}

[System.Serializable]
public class InventorySlot
{
    public ItemData data;
    public GameObject worldObject;
    
    // === NEW: INSTANCE STATE TRACKING ===
    [Tooltip("The current real-time state of this specific item in the player's pocket")]
    public ItemState currentState = ItemState.Unused;
    
    [Tooltip("How many uses this specific item has left")]
    public int remainingUses;
}