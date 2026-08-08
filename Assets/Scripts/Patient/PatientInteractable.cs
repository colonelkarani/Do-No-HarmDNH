using System.Collections.Generic;
using UnityEngine;

public class PatientInteract : MonoBehaviour, IInteractable
{
    public PatientController patientController;
    [Header("Hospital Stations")]
    public List<HospitalStation> hospitalStations;

     [Header("UI ")]
    [Tooltip("Drag your Canvas (which has the UIManager) here")]
    public UIManager uiManager;
    [SerializeField] private TabletViewer tabletViewer;

    [SerializeField] private PlayerController playerController; // we'll cache this

    public void Interact()
    {
        if (patientController == null) return;

        // Find the player controller (could be cached)
        if (playerController == null)
            playerController = FindFirstObjectByType<PlayerController>();

        if (playerController == null) return;

        uiManager.OpenPatientActions(patientController,playerController);
        tabletViewer?.SetTarget(patientController);
    }

    public string GetInteractPrompt()
    {
        if (hospitalStations == null || hospitalStations.Count == 0)
            return "No stations configured";
        else
            return "Press E to interact with patient";
    }
}