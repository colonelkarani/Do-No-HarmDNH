using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    public PlayerInventory inventory;
    public Transform slotContainer;
    public GameObject slotPrefab;

    [Header("Selection Highlight")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new Color(1f, 0.85f, 0.2f); // amber highlight
    [SerializeField] private Color emptyColor = new Color(0.2f, 0.2f, 0.2f, 1f);

    private List<Image> generatedSlots = new List<Image>();
    private List<Button> generatedButtons = new List<Button>();

    void Start()
    {
        GenerateSlots();
        RefreshVisuals();
    }

    private void OnEnable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged += RefreshVisuals;
            inventory.OnSelectionChanged += RefreshVisuals;
            RefreshVisuals();
        }
    }

    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= RefreshVisuals;
            inventory.OnSelectionChanged -= RefreshVisuals;
        }
    }

    private void GenerateSlots()
    {
        foreach (Transform child in slotContainer)
            Destroy(child.gameObject);
        generatedSlots.Clear();
        generatedButtons.Clear();

        for (int i = 0; i < inventory.maxSlots; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, slotContainer);
            Image slotImage = newSlot.GetComponent<Image>();
            Button slotButton = newSlot.GetComponent<Button>();

            int capturedIndex = i; // avoid the foreach-lambda gotcha
            if (slotButton != null)
                slotButton.onClick.AddListener(() => inventory.SelectSlot(capturedIndex));

            generatedSlots.Add(slotImage);
            generatedButtons.Add(slotButton);
        }
    }

    private void RefreshVisuals()
    {
        for (int i = 0; i < generatedSlots.Count; i++)
        {
            if (i < inventory.items.Count)
            {
                InventorySlot slot = inventory.items[i];
                SampleInstance sample = slot.worldObject != null ? slot.worldObject.GetComponent<SampleInstance>() : null;

                // Sprite selection — contamination takes priority over "used", "used" over "filled", "filled" over base icon.
                if (slot.currentState == ItemState.Contaminated && slot.data.contaminatedIcon != null)
                    generatedSlots[i].sprite = slot.data.contaminatedIcon;
                else if (slot.currentState == ItemState.Used && slot.data.usedIcon != null)
                    generatedSlots[i].sprite = slot.data.usedIcon;
                else if (sample != null && slot.data.filledIcon != null)
                    generatedSlots[i].sprite = slot.data.filledIcon;
                else
                    generatedSlots[i].sprite = slot.data.icon;

                // Color/tint selection
                if (inventory.SelectedSlot == slot)
                {
                    generatedSlots[i].color = selectedColor;
                }
                else if (slot.currentState == ItemState.Contaminated)
                {
                    generatedSlots[i].color = slot.data.contaminatedIcon != null ? normalColor : slot.data.contaminatedTint;
                }
                else if (slot.currentState == ItemState.Used && slot.data.usedIcon == null)
                {
                    generatedSlots[i].color = slot.data.usedTint;
                }
                else
                {
                    generatedSlots[i].color = normalColor;
                }

                if (generatedButtons[i] != null) generatedButtons[i].interactable = true;
            }
            else
            {
                generatedSlots[i].sprite = null;
                generatedSlots[i].color = emptyColor;
                if (generatedButtons[i] != null) generatedButtons[i].interactable = false;
            }
        }
    }
}