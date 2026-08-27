using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PatientController))]
public class PatientInteract : MonoBehaviour, IInteractable, IServiceConsumer
{
    private PatientController patientController;
    [Header("Hospital Stations")]
    [Tooltip("Leave empty to automatically offer every HospitalStation currently registered.")]
    [SerializeField] private List<HospitalStation> stationOverride;

    private IStationRegistry _stations;
    public void Inject(IGameServices services) => _stations = services.Stations;

    public List<HospitalStation> AvailableStations =>
        (stationOverride != null && stationOverride.Count > 0)
            ? stationOverride
            : new List<HospitalStation>(_stations.AllStations);

    private void Awake() => patientController = GetComponent<PatientController>();

    public void Interact(PlayerController player)
    {
        if (patientController == null) return;
        patientController.ClaimIfUnassigned(player);
        var uiManager = player.GetComponentInChildren<UIManager>();
        if (uiManager == null) { Debug.LogError($"{player.name}: no UIManager found ??? can't open patient actions."); return; }
        uiManager.OpenPatientActions(patientController, player);
        player.GetComponentInChildren<TabletViewer>()?.SetTarget(patientController);
    }

    public string GetInteractPrompt(PlayerController player) => "Press E to interact with patient";
}
