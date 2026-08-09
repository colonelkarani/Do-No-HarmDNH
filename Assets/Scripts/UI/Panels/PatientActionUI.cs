using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class PatientActionUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private UIManager uiManager;

    private PatientController currentPatient;
    private PlayerController playerController;
    private List<HospitalStation> availableStations;

    public void Show(PatientController patient, PlayerController player)
    {
        currentPatient = patient;
        playerController = player;

        var interact = patient.GetComponent<PatientInteract>();
        availableStations = interact != null ? interact.hospitalStations : new List<HospitalStation>();

        if (titleText != null) titleText.text = $"Actions for {patient.name}";

        ClearButtons();
        CreateButton("History", OnHistorySelected);
        CreateButton("Examine (bedside)", OnExamineSelected);
        CreateButton("Examination Chart", OnExamChartSelected); 
        CreateButton("Send to Station", OnSendToStationSelected);
        CreateButton("Investigations", OnInvestigationsSelected);

        panelRoot.SetActive(true);
    }

    private void OnExamineSelected()
    {
        if (playerController == null || currentPatient == null) return;
        playerController.StartExaminingPatient(currentPatient);
        uiManager.HideAllPanels();
    }

    private void OnSendToStationSelected()
    {
        if (currentPatient == null || uiManager == null) return;
        uiManager.OpenStationSelect(currentPatient, availableStations);
    }

    void OnHistorySelected()
    {
        if (currentPatient == null || uiManager == null) return;
        uiManager.OpenHistorySystems(currentPatient);
    }

    void OnExamChartSelected()
    {
        if (currentPatient == null || uiManager == null) return;
        uiManager.OpenExamSystems(currentPatient);
    }

    void OnInvestigationsSelected()
    {
        if (currentPatient == null || uiManager == null || playerController == null) return;
        var inventory = playerController.GetComponent<PlayerInventory>();
        uiManager.OpenInvestigations(currentPatient, inventory);
    }

    public void Hide()
    {
        currentPatient = null;
        playerController = null;
        ClearButtons();
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void CreateButton(string label, System.Action onClick)
    {
        GameObject btnObj = Instantiate(buttonPrefab, buttonContainer);
        btnObj.GetComponentInChildren<TextMeshProUGUI>().text = label;
        btnObj.GetComponent<Button>().onClick.AddListener(() => onClick());
    }

    private void ClearButtons()
    {
        for (int i = buttonContainer.childCount - 1; i >= 0; i--)
            Destroy(buttonContainer.GetChild(i).gameObject);
    }
}