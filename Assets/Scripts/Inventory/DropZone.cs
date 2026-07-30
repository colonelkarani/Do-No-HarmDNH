using UnityEngine;

public class DropZone : MonoBehaviour, IInteractable
{
    [Header("Drop Settings")]
    [Tooltip("Create an empty GameObject just above the bin and drag it here. This is where the item will be placed.")]
    public Transform dropPoint;
    [Tooltip("Check this true for a trash bin (item disappears). Check false for a table (item stays).")]
    public bool destroyItemWhenDropped = true;

    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private PlayerIKDrop playerIKDrop;

    public void Interact()
    {
  
        // Safety checks
        if (playerInventory == null || playerIKDrop == null) return;
        if (playerIKDrop.IsDropping) return; // Already dropping something
        
        // If hands are empty, do nothing
        if (!playerInventory.IsHoldingItem) return;

        // 1. Get the item out of the pocket logically
        GameObject item = playerInventory.RetrieveItem();

        // 2. Tell the player to play the drop animation to our drop point
        playerIKDrop.DropItem(item, dropPoint.position, destroyItemWhenDropped);
    }

    public string GetInteractPrompt()
    {

        if (playerInventory != null && playerInventory.IsHoldingItem)
        {
            string action = destroyItemWhenDropped ? "Throw away" : "Place";
            return $"Press E to {action} {playerInventory.GetLastItemName()}";
        }

        return "Press E to Return to Bin"; // Fallback text
    }
}