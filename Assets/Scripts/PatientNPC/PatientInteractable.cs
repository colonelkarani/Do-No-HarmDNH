using System.Collections.Generic;
using UnityEngine;

public class PatientInteract : MonoBehaviour, IInteractable
{
    public PatientController patientController;
    [Header("Hospital Stations")]
    public List<HospitalStation> hospitalStations;

    [Header("UI")]
    [SerializeField] private StationSelectUI stationSelectUI;
    [SerializeField] private PatientActionUI patientActionUI;

    [SerializeField] private PlayerController playerController; // we'll cache this

    public void Interact()
    {
        if (patientController == null) return;

        // Find the player controller (could be cached)
        if (playerController == null)
            playerController = FindFirstObjectByType<PlayerController>();

        if (playerController == null) return;

        // Show the action panel with both choices
        if (patientActionUI != null)
            patientActionUI.Show(patientController, playerController);
    }

    // This is called from PatientActionUI when "Send to Station" is chosen
    public void ShowStationSelection()
    {
        if (stationSelectUI != null && hospitalStations != null)
            stationSelectUI.Show(patientController, hospitalStations);
    }

    public string GetInteractPrompt()
    {
        if (hospitalStations == null || hospitalStations.Count == 0)
            return "No stations configured";
        else
            return "Press E to interact with patient";
    }
}