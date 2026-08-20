using UnityEngine;
using System.Collections.Generic;

public class PatientInteract : MonoBehaviour, IInteractable
{
    public PatientController patientController;

    [Header("Hospital Stations")]
    [Tooltip("Leave empty to automatically offer every HospitalStation currently in the scene. " +
             "Only fill this in if THIS patient should be restricted to a specific subset of stations.")]
    [SerializeField] private List<HospitalStation> stationOverride;

    public List<HospitalStation> AvailableStations =>
        (stationOverride != null && stationOverride.Count > 0)
            ? stationOverride
            : new List<HospitalStation>(HospitalStation.AllStations);

    [Header("UI")]
    [Tooltip("Drag your Canvas (which has the UIManager) here")]
    public UIManager uiManager;
    [SerializeField] private TabletViewer tabletViewer;

    public void Interact(PlayerController player)
    {
        if (patientController == null) return;
       
        uiManager.OpenPatientActions(patientController, player);
        tabletViewer?.SetTarget(patientController);
    }

    public string GetInteractPrompt(PlayerController player)
    {
        return "Press E to interact with patient";
    }
}