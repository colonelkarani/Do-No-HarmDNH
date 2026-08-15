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

    [Header("Used/Worn Visuals")]
[Tooltip("Sprite shown once this item is marked Used. Optional — leave empty to just tint the normal icon instead.")]
public Sprite usedIcon;
[Tooltip("Sprite shown once this item is marked Contaminated. Optional — leave empty to just tint instead.")]
public Sprite contaminatedIcon;
[Tooltip("Tint applied when Used and no usedIcon is set (e.g. dirty brown for a used swab/needle).")]
public Color usedTint = new Color(0.55f, 0.4f, 0.25f); // brownish default
[Tooltip("Tint applied when Contaminated and no dedicated sprite is set.")]
public Color contaminatedTint = new Color(0.8f, 0.2f, 0.2f); // reddish default

    [Header("Disposal Rules")]
    [Tooltip("Where does this item go when the player is done with it?")]
    public DisposalMethod disposalMethod = DisposalMethod.SanitaryMedicalWasteBin;
    
    [Header("Consumable Settings")]
    public bool isConsumable = false; 
}