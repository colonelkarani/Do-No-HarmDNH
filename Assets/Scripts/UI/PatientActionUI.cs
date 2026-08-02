using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PatientActionUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private StationSelectUI stationUI;

    private PatientController currentPatient;
    private PlayerController playerController;  // needed to start examination

    

    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    // Called from PatientInteract
    public void Show(PatientController patient, PlayerController player)
    {
        currentPatient = patient;
        playerController = player;

        if (titleText != null)
            titleText.text = $"Actions for {patient.name}";

        ClearButtons();

        // --- Button 1: Examine ---
        CreateButton("Examine", () => OnExamineSelected());

        // --- Button 2: Send to Station ---
        CreateButton("Send to Station", () => OnSendToStationSelected());

        panelRoot.SetActive(true);
    }

    private void CreateButton(string label, System.Action onClick)
    {
        GameObject btnObj = Instantiate(buttonPrefab, buttonContainer);
        TextMeshProUGUI labelText = btnObj.GetComponentInChildren<TextMeshProUGUI>();
        labelText.text = label;
        Button btn = btnObj.GetComponent<Button>();
        btn.onClick.AddListener(() => onClick());
    }

    private void OnExamineSelected()
    {
        if (playerController == null || currentPatient == null)
         {
            Debug.Log("PlayerController or patient was not found");
            return;
        }

        // Tell the player controller to switch to the examining state,
        // passing the patient as the target.
        playerController.StartExaminingPatient(currentPatient);

        Hide();
    }

    private void OnSendToStationSelected()
    {
        if (currentPatient == null) 
        {
            Debug.Log("There was no current patient");
            return;
        }
        // We need to show the station selection UI.
        // Find the StationSelectUI in the scene (or you could reference it directly).
        if (stationUI != null)
        {
            // PatientInteract has a list of stations; but here we don't have it.
            // Instead, we'll use the list from PatientInteract – or we can pass it.
            // Better: Let PatientInteract handle showing station UI after we hide.
            // So we just close this panel and let PatientInteract know to open station UI.
            // We'll use a callback.
            // For simplicity, we'll tell PatientInteract to show station UI.
            // We'll add a method in PatientInteract to do that.
            // Alternatively, we can pass the station list to this script, but PatientInteract has it.
            // Let's find PatientInteract on the patient and call a method.
            PatientInteract interact = currentPatient.GetComponent<PatientInteract>();
            if (interact != null)
            {
                interact.ShowStationSelection();
            }
        } else
        {
            Debug.Log("No station UI was found");
        }

        Hide();
    }

    public void Hide()
    {
        currentPatient = null;
        playerController = null;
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