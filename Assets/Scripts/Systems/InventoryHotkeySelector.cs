using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryHotkeySelector : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private InputActionReference selectSlot1;
    [SerializeField] private InputActionReference selectSlot2;
    [SerializeField] private InputActionReference selectSlot3;
    [SerializeField] private InputActionReference selectSlot4;

    private void OnEnable()
    {
        selectSlot1?.action.Enable();
        selectSlot2?.action.Enable();
        selectSlot3?.action.Enable();
        selectSlot4?.action.Enable();
    }

    private void OnDisable()
    {
        selectSlot1?.action.Disable();
        selectSlot2?.action.Disable();
        selectSlot3?.action.Disable();
        selectSlot4?.action.Disable();
    }

    private void Update()
    {
        if (selectSlot1 != null && selectSlot1.action.WasPressedThisFrame()) inventory.SelectSlot(0);
        if (selectSlot2 != null && selectSlot2.action.WasPressedThisFrame()) inventory.SelectSlot(1);
        if (selectSlot3 != null && selectSlot3.action.WasPressedThisFrame()) inventory.SelectSlot(2);
        if (selectSlot4 != null && selectSlot4.action.WasPressedThisFrame()) inventory.SelectSlot(3);
    }
}