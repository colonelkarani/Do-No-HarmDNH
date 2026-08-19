using UnityEngine;
// Attached at runtime to items placed in a non-destroying DropZone slot, so the
// slot can be released again if the item is picked back up via WorldItem.
public class DropZoneSlotOccupant : MonoBehaviour
{
    [HideInInspector] public DropZone zone;
    [HideInInspector] public DropZoneSlot slot;
}