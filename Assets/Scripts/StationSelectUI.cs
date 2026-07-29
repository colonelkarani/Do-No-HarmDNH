using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// ============================================================================
// ******************* THIS FILE WAS GENERATED WITH AI ***********************
// ============================================================================


// ============================================================================
// FILE: StationSelectUI.cs
// ============================================================================
// Put this on a Canvas panel containing:
//   StationSelectPanel
//    └── ButtonContainer (empty object with a Vertical Layout Group,
//        so spawned buttons stack automatically without manual positioning)
//
// Start the panel INACTIVE. Assign a simple button prefab (a Button with
// one child TextMeshProUGUI) to buttonPrefab.
//
// Same "spawn one button per item" pattern as your Labs/Imaging lists from
// the chart UI — buttons are created fresh each time Show() is called and
// destroyed when hidden, so the list always matches whatever station
// options are passed in.
// ============================================================================

public class StationSelectUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TextMeshProUGUI titleText; // optional — e.g. "Send patient to..."

    private PatientController currentPatient;

    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    // Called from PatientInteract.Interact(). Pass the patient being
    // ordered, and the list of stations this specific patient is allowed
    // to visit (their existing hospitalStations list).
    public void Show(PatientController patient, List<HospitalStation> stations)
    {
        currentPatient = patient;

        if (titleText != null)
            titleText.text = "Send patient to...";

        ClearButtons();

        foreach (HospitalStation stationOption in stations)
        {
            HospitalStation captured = stationOption; // local copy — same
            // reasoning as the foreach-lambda gotcha from your Labs list:
            // without this, every button would end up referring to
            // whichever station was LAST in the loop.

            GameObject buttonObj = Instantiate(buttonPrefab, buttonContainer);

            TextMeshProUGUI label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            label.text = captured.IsOccupied
                ? $"{captured.stationType} "
                : captured.stationType.ToString();

            Button btn = buttonObj.GetComponent<Button>();
            btn.interactable = !captured.IsOccupied; // can't pick an occupied station at all
            btn.onClick.AddListener(() => OnStationChosen(captured));
        }

        panelRoot.SetActive(true);
    }

    private void OnStationChosen(HospitalStation station)
    {
        if (currentPatient != null)
            currentPatient.OrderToStation(station);

        Hide();
    }

    public void Hide()
    {
        currentPatient = null;
        ClearButtons();
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    private void ClearButtons()
    {
        for (int i = buttonContainer.childCount - 1; i >= 0; i--)
            Destroy(buttonContainer.GetChild(i).gameObject);
    }
}