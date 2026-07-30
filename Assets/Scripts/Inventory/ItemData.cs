using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "DoNoHarm/Item")]
public class ItemData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemName;
    public Sprite icon;
    public GameObject worldPrefab;  

     [Header("Usage")]
    [Tooltip("Check this true for Coffee, Burgers, etc.")]
    public bool isConsumable = false; 
}
