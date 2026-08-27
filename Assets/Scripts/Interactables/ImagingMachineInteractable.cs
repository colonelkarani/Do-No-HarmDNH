using UnityEngine;

public class ImagingMachineInteract : MonoBehaviour, IInteractable, IServiceConsumer
{
    [Header("Linked Bay")]
    [Tooltip("The HospitalStation (ImagingBay type) this machine images patients at")]
    public HospitalStation linkedStation;
    [Header("Imaging Modality")]
    public ImagingModality modality;
    [Header("UI")]
    public UIManager uiManager;

    private IWarningPresenter _warnings;
    public void Inject(IGameServices services) => _warnings = services.Warnings;

    public void Interact(PlayerController player)
    {
        if (linkedStation == null || linkedStation.occupyingPatient == null)
        {
            _warnings?.ShowWarning("No patient waiting at this bay.");
            return;
        }
        uiManager.OpenImagingFlow(linkedStation.occupyingPatient, modality, transform, player);
    }

    public string GetInteractPrompt(PlayerController player)
    {
        if (linkedStation != null && linkedStation.occupyingPatient != null)
            return $"Press E to operate imaging console for {linkedStation.occupyingPatient.name}";
        return "No patient present";
    }
}
