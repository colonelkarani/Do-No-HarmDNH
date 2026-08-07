using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag your Player object here (it has the PlayerInventory script)")]
    public PlayerInventory inventory;
    
    [Tooltip("Drag an empty UI GameObject here to act as the container. Add a HorizontalLayoutGroup to it!")]
    public Transform slotContainer;
    
    [Tooltip("Drag the SlotPrefab you made from the Project window here")]
    public GameObject slotPrefab;

    // Keeps track of the UI images we generate
    private List<Image> generatedSlots = new List<Image>();

    void Start()
    {
        GenerateSlots();
    }

private void OnEnable()
{
    if (inventory != null)
    {
        inventory.OnInventoryChanged += RefreshVisuals;
        RefreshVisuals(); // catch up immediately in case something changed while this was disabled
    }
}

private void OnDisable()
{
    if (inventory != null)
        inventory.OnInventoryChanged -= RefreshVisuals;
}

    /// <summary>
    /// Runs once at the start to create the empty boxes
    /// </summary>
    private void GenerateSlots()
    {
        // Clear out any old slots if we restart
        foreach (Transform child in slotContainer) 
        {
            Destroy(child.gameObject);
        }
        generatedSlots.Clear();

        // Create exactly as many slots as the inventory allows
        for (int i = 0; i < inventory.maxSlots; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, slotContainer);
            Image slotImage = newSlot.GetComponent<Image>();
            generatedSlots.Add(slotImage);
        }
    }

    /// <summary>
    /// Runs every frame to update the icons based on what's in our pocket
    /// </summary>
    private void RefreshVisuals()
    {
        // Loop through all the UI slots we made
        for (int i = 0; i < generatedSlots.Count; i++)
        {
            // If we have an item for this slot index, show its icon
            if (i < inventory.items.Count)
            {
                ItemData data = inventory.items[i].data;
                generatedSlots[i].sprite = data.icon; // Shows the icon from ScriptableObject
                
                // Optional: Make it bright white if it has an item
                generatedSlots[i].color = Color.white; 
            }
            else
            {
                // If the slot is empty, remove the icon
                generatedSlots[i].sprite = null;
                
                // Optional: Make it darker to show it's empty
                generatedSlots[i].color = new Color(0.2f, 0.2f, 0.2f, 1f); 
            }
        }
    }
}