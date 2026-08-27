using UnityEngine;
using UnityEngine.Animations.Rigging;
using System.Collections;

public class WorldItem : MonoBehaviour, IInteractable, IServiceConsumer
{
    [Header("Item Info")]
    public ItemData itemData;
    [Header("Animation & Timings")]
    [SerializeField] private float reachDuration = 0.5f;
    [SerializeField] private float toPocketSpeed = 2.5f;
    [SerializeField] private float blendSpeed = 4f;
    private bool isBeingPickedUp = false;

    private IWarningPresenter _warnings;
    public void Inject(IGameServices services) => _warnings = services.Warnings;

    public void Interact(PlayerController player)
    {
        if (isBeingPickedUp) return;
        var rig = player.GetComponent<PlayerIKDrop>();
        var inventory = player.GetComponent<PlayerInventory>();
        if (rig == null || inventory == null) return;
        if (inventory.IsFull)
        {
            _warnings?.ShowWarning("Hands are full! Drop something first.");
            return;
        }
        var occupantTag = GetComponent<DropZoneSlotOccupant>();
        if (occupantTag != null)
        {
            occupantTag.zone.ReleaseSlot(occupantTag.slot);
            Destroy(occupantTag);
        }
        StartCoroutine(PickupSequence(player, rig, inventory));
    }

    private IEnumerator PickupSequence(PlayerController player, PlayerIKDrop rig, PlayerInventory inventory)
    {
        var playerAnimator = player.GetComponent<Animator>();
        isBeingPickedUp = true;
        rig.HandIKTarget.position = transform.position;
        rig.UpdateHintPosition();
        if (playerAnimator != null) playerAnimator.SetTrigger("Grab");
        yield return new WaitForSeconds(reachDuration);

        float blendTime = 0;
        while (blendTime < 1f)
        {
            blendTime += Time.deltaTime * blendSpeed;
            rig.ArmConstraint.weight = Mathf.Lerp(0f, 1f, blendTime);
            rig.UpdateHintPosition();
            yield return null;
        }

        transform.SetParent(rig.HandIKTarget);
        transform.localPosition = Vector3.zero;

        float trackTime = 0;
        Vector3 reachedItemPos = rig.HandIKTarget.position;
        while (trackTime < 1f)
        {
            trackTime += Time.deltaTime * toPocketSpeed;
            rig.HandIKTarget.position = Vector3.Lerp(reachedItemPos, rig.PocketAnchor.position, trackTime);
            rig.UpdateHintPosition();
            yield return null;
        }

        isBeingPickedUp = false;

        if (itemData != null)
        {
            inventory.StoreItem(itemData, this.gameObject);
        }
        else
        {
            ItemData fallback = ScriptableObject.CreateInstance<ItemData>();
            fallback.itemName = "Unknown";
            inventory.StoreItem(fallback, this.gameObject);
        }

        blendTime = 0;
        while (blendTime < 1f)
        {
            blendTime += Time.deltaTime * blendSpeed;
            rig.ArmConstraint.weight = Mathf.Lerp(1f, 0f, blendTime);
            yield return null;
        }
    }

    public string GetInteractPrompt(PlayerController player)
    {
        string name = (itemData != null) ? itemData.itemName : "Item";
        return "Press E to Pick Up " + name;
    }
}
