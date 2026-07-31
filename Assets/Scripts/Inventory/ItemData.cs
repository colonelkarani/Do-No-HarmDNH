using UnityEngine;

public enum ItemCategory
{
    Diagnostic,      // BP cuff, thermometer, stethoscope, pulse ox
    Medication,
    Consumable,       // coffee, burger, etc.
    ProcedureTool,
    Miscellaneous
}

[CreateAssetMenu(fileName = "New Item", menuName = "DoNoHarm/Item")]
public class ItemData : ScriptableObject
{

    
    [Header("Basic Info")]
    public string itemName;
    public Sprite icon;
    public GameObject worldPrefab;  

    // ADD:
    [Header("Category")]
    [Tooltip("Used for interchangeability — e.g. 'any Diagnostic tool' rather than one exact asset.")]
    public ItemCategory category = ItemCategory.Miscellaneous;

     [Header("Usage")]
    [Tooltip("Check this true for Coffee, Burgers, etc.")]
    public bool isConsumable = false; 
}
