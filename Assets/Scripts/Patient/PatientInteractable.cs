using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(PatientController))]
public class PatientInteract : MonoBehaviour, IInteractable
{
    private PatientController patientController;

    [Header("Hospital Stations")]
    [Tooltip("Leave empty to automatically offer every HospitalStation currently in the scene.")]
    [SerializeField] private List<HospitalStation> stationOverride;

    public List<HospitalStation> AvailableStations =>
        (stationOverride != null && stationOverride.Count > 0)
            ? stationOverride
            : new List<HospitalStation>(HospitalStation.AllStations);

    private void Awake()
    {
        patientController = GetComponent<PatientController>();
    }

    public void Interact(PlayerController player)
    {
        if (patientController == null) return;
        patientController.ClaimIfUnassigned(player);   // ← added

        var uiManager = player.GetComponentInChildren<UIManager>();
        if (uiManager == null) { Debug.LogError($"{player.name}: no UIManager found — can't open patient actions."); return; }

        uiManager.OpenPatientActions(patientController, player);
        player.GetComponentInChildren<TabletViewer>()?.SetTarget(patientController);
    }

    public string GetInteractPrompt(PlayerController player)
    {
        return "Press E to interact with patient";
    }
}