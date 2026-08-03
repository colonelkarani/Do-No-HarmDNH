using UnityEngine;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    private UIStateMachine stateMachine;

    [Header("UI Panels")]
    public GameObject patientActionPanel;
    public GameObject stationSelectPanel;

    // Context data — set right before a transition, read by EnterState
    [HideInInspector] public PatientController contextPatient;
    [HideInInspector] public PlayerController contextPlayer;
    [HideInInspector] public List<HospitalStation> contextStations;

    // Cached states — same pattern as PlayerController/PatientController
    public HUDState hudState { get; private set; }
    public PatientActionUIState patientActionUIState { get; private set; }
    public StationSelectUIState stationSelectUIState { get; private set; }

    private void Awake()
    {
        hudState = new HUDState();
        patientActionUIState = new PatientActionUIState();
        stationSelectUIState = new StationSelectUIState();

        stateMachine = new UIStateMachine(this, hudState);
        HideAllPanels();
    }

    public void UpdateUI() => stateMachine?.Tick();

    public void OpenPatientActions(PatientController patient, PlayerController player)
    {
        contextPatient = patient;
        contextPlayer = player;
        stateMachine.ChangeState(patientActionUIState);
    }

    public void OpenStationSelect(PatientController patient, List<HospitalStation> stations)
    {
        contextPatient = patient;
        contextStations = stations;
        stateMachine.ChangeState(stationSelectUIState);
    }


    public void GoBack() => stateMachine.GoBack();
    public void CloseUI() => stateMachine.GoToRoot(hudState);

    public void HideAllPanels()
    {
        if (patientActionPanel != null) patientActionPanel.SetActive(false);
        if (stationSelectPanel != null) stationSelectPanel.SetActive(false);
    }
}