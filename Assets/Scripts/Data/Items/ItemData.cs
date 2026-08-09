using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "DoNoHarm/Item")]
public class ItemData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemName;
    public Sprite icon;
    public GameObject worldPrefab;  
    public ItemCategory category;

    [Header("Usage Rules")]
    public ItemUsageType usageType = ItemUsageType.SingleUse;
    [Tooltip("If MultiUse, how many times can it be used before it breaks or needs servicing?")]
    public int maxUses = 1; 
    
    [Header("Sterility & Safety")]
    [Tooltip("Does this item MUST be sterile to use? (e.g., Needles vs. Stethoscope)")]
    public bool requiresSterility = false;

    [Header("Sample Container Visuals")]
    [Tooltip("Sprite shown once this container has a sample in it (e.g., filled test tube). Leave empty if this item is never a sample container.")]
    public Sprite filledIcon;

    [Header("Disposal Rules")]
    [Tooltip("Where does this item go when the player is done with it?")]
    public DisposalMethod disposalMethod = DisposalMethod.SanitaryMedicalWasteBin;
    
    [Header("Consumable Settings")]
    public bool isConsumable = false; 
}