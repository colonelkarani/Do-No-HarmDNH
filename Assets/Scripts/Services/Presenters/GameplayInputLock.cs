using UnityEngine;
using Unity.Cinemachine;

public interface IGameplayInputLock
{
    void RequestUnlock();
    void Release();
}

public class GameplayInputLock : MonoBehaviour, IGameplayInputLock
{
    [SerializeField] private CinemachineInputAxisController cameraInputController;
    private int lockCount = 0;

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
