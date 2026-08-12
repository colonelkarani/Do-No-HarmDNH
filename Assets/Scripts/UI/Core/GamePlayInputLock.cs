using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Single source of truth for "should the mouse cursor be free for UI right now". Any system
/// that opens something the player needs to click - the PatientAction/Cupboard/Imaging flow
/// (via UIManager), the Tablet, a future pause menu, etc. - calls RequestUnlock() when it opens
/// and Release() when it closes.
///
/// Reference-counted on purpose: if two overlays are open at once (e.g. Tablet opened on top of
/// a patient action menu), closing the first one won't yank the cursor away from the second.
/// The cursor only re-locks once EVERY requester has released.
/// </summary>
public class GameplayInputLock : MonoBehaviour
{
    public static GameplayInputLock Instance { get; private set; }

    [Tooltip("The camera's look-input controller, disabled while any UI holds the lock")]
    [SerializeField] private CinemachineInputAxisController cameraInputController;

    private int lockCount = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public void RequestUnlock()
    {
        lockCount++;
        Apply();
    }

    public void Release()
    {
        lockCount = Mathf.Max(0, lockCount - 1);
        Apply();
    }

    private void Apply()
    {
        bool uiOpen = lockCount > 0;
        if (cameraInputController != null) cameraInputController.enabled = !uiOpen;
        Cursor.lockState = uiOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = uiOpen;
    }
}