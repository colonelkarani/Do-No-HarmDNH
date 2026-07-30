using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "DoNoHarm/Item")]
public class ItemData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemName;
    public Sprite icon;
    public GameObject worldPrefab;  // 3D model for world representation
}
