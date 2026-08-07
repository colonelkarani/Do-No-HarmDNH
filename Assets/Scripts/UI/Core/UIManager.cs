using UnityEngine;
using Unity.Cinemachine;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    private UIStateMachine stateMachine;

    [Header("UI Panels")]
    public GameObject patientActionPanel;
    public GameObject stationSelectPanel;
    public GameObject historySystemSelectPanel;
    public GameObject historyQuestionSelectPanel;

    [Header("Examination Checkboxes")]
    public List<GameObject> ExaminationBoxes = new List<GameObject>();

    [Header("Camera")]
    public CinemachineInputAxisController CameraInputController;

    [Header("Databases")]
    public HistoryQuestionDatabase globalHistoryDatabase;

    // Context data — set right before a transition, read by EnterState
    [HideInInspector] public PatientController contextPatient;
    [HideInInspector] public PlayerController contextPlayer;
    [HideInInspector] public List<HospitalStation> contextStations;
    [HideInInspector] public MedicalSystem contextSystem;

    // Cached states — same pattern as PlayerController/PatientController
    public HUDState hudState { get; private set; }
    public PatientActionUIState patientActionUIState { get; private set; }
    public StationSelectUIState stationSelectUIState { get; private set; }
    public HistorySystemSelectUIState historySystemSelectUIState { get; private set; }
    public HistoryQuestionSelectUIState historyQuestionSelectUIState { get; private set; }

    private void Awake()
    {
        hudState = new HUDState();
        patientActionUIState = new PatientActionUIState();
        stationSelectUIState = new StationSelectUIState();
        historySystemSelectUIState = new HistorySystemSelectUIState();
        historyQuestionSelectUIState = new HistoryQuestionSelectUIState();

        stateMachine = new UIStateMachine(this, hudState);

        HideAllPanels();
       //ExaminationIconsToggle(false);
    }

    public void UpdateUI()
{
    stateMachine?.Tick();

    // If a patient-related panel is open and the player walks out of range, close it
    if (stateMachine.CurrentState != hudState && contextPatient != null && contextPlayer != null)
    {
        float sqrDist = (contextPatient.transform.position - contextPlayer.transform.position).sqrMagnitude;
        float radius = contextPlayer.interactRadius;

        if (sqrDist > radius * radius)
        {
            CloseUI();
        }
    }
}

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

    public void OpenHistorySystems(PatientController patient)
    {
        contextPatient = patient;
        stateMachine.ChangeState(historySystemSelectUIState);
    }

    public void OpenHistoryQuestions(PatientController patient, MedicalSystem system)
    {
        contextPatient = patient;
        contextSystem = system; // Save the chosen system to context
        stateMachine.ChangeState(historyQuestionSelectUIState);
    }

    public void GoBack() => stateMachine.GoBack();
    public void CloseUI() => stateMachine.GoToRoot(hudState);

    public void HideAllPanels()
    {
        if (patientActionPanel != null) patientActionPanel.SetActive(false);
        if (stationSelectPanel != null) stationSelectPanel.SetActive(false);
        if (historySystemSelectPanel != null) historySystemSelectPanel.SetActive(false);
        if (historyQuestionSelectPanel != null) historyQuestionSelectPanel.SetActive(false);
    }

    public void ExaminationIconsToggle(bool isOpened)
    {
    //     if (isOpened)
    //     {
    //         foreach (GameObject examinationIcon in ExaminationBoxes)
    //         {
    //             examinationIcon.SetActive(isOpened);
    //         }
    //     }
    //     else
    //     {
    //         foreach (GameObject examinationIcon in ExaminationBoxes)
    //         {
    //             examinationIcon.SetActive(isOpened);
    //         }
    //     }
    // }
    if (isOpened)
    {
            Debug.Log("I am toggling examination ON");
        
    }else
        {
            Debug.Log("I am toggling examination off");
        }
    }
}