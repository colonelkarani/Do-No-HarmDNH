using UnityEngine;
using Unity.Cinemachine;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    private UIStateMachine stateMachine;

    [Header("UI Panels")]
    public GameObject patientActionPanel;
    public GameObject stationSelectPanel;
    public GameObject historyCategorySelectPanel;
    public GameObject historySystemSelectPanel;
    public GameObject historyQuestionSelectPanel;

    [Header("Examination Panels")]
    public GameObject examSystemSelectPanel;
    public GameObject examTypeSelectPanel;
    public GameObject examSiteSelectPanel;


    [Header("Draw Sample Panels")]
    public GameObject drawSampleSourceSelectPanel;
    public GameObject drawSamplePanelSelectPanel;

    [Header("Imaging Panels")]
    public GameObject imagingRegionSelectPanel;
    public GameObject imagingRequestSelectPanel;


    [Header("Examination Checkboxes")]
    public List<GameObject> ExaminationBoxes = new List<GameObject>();

    [Header("Camera")]
    public CinemachineInputAxisController CameraInputController;


    [Header("Databases")]
    public HistoryQuestionDatabase globalHistoryDatabase;
    public ExaminationDatabase globalExamDatabase;
    public LabPanelDatabase globalLabPanelDatabase;
    public ImagingRequestDatabase globalImagingDatabase;

    // Context data — set right before a transition, read by EnterState
    [HideInInspector] public PatientController contextPatient;
    [HideInInspector] public PlayerController contextPlayer;
    [HideInInspector] public List<HospitalStation> contextStations;
    [HideInInspector] public MedicalSystem contextSystem;
    [HideInInspector] public ExamType contextExamType;
    [HideInInspector] public SampleSourceType contextSampleSource;
    [HideInInspector] public PlayerInventory contextPlayerInventory;
    [HideInInspector] public ImagingModality contextImagingModality; 
    [HideInInspector] public BodyRegion contextImagingRegion;     
    [HideInInspector] public string contextQuestionListTitle;       
[HideInInspector] public List<HistoryQuestionTemplate> contextQuestionList;

    // Cached states
    public HUDState hudState { get; private set; }
    public PatientActionUIState patientActionUIState { get; private set; }
    public StationSelectUIState stationSelectUIState { get; private set; }
    public HistoryCategorySelectUIState historyCategorySelectUIState { get; private set; }
    public HistorySystemSelectUIState historySystemSelectUIState { get; private set; }
    public HistoryQuestionSelectUIState historyQuestionSelectUIState { get; private set; }
    public ExamSystemSelectUIState examSystemSelectUIState { get; private set; }
    public ExamTypeSelectUIState examTypeSelectUIState { get; private set; }
    public ExamSiteSelectUIState examSiteSelectUIState { get; private set; }
    public DrawSampleSourceSelectUIState drawSampleSourceSelectUIState { get; private set; }
    public DrawSamplePanelSelectUIState drawSamplePanelSelectUIState { get; private set; }
    public ImagingRegionSelectUIState imagingRegionSelectUIState { get; private set; }
    public ImagingRequestSelectUIState imagingRequestSelectUIState { get; private set; }

    private void Awake()
    {
        hudState = new HUDState();
        patientActionUIState = new PatientActionUIState();
        stationSelectUIState = new StationSelectUIState();
        historyCategorySelectUIState = new HistoryCategorySelectUIState();
        historySystemSelectUIState = new HistorySystemSelectUIState();
        historyQuestionSelectUIState = new HistoryQuestionSelectUIState();
        examSystemSelectUIState = new ExamSystemSelectUIState();
        examTypeSelectUIState = new ExamTypeSelectUIState();
        examSiteSelectUIState = new ExamSiteSelectUIState();
        drawSampleSourceSelectUIState = new DrawSampleSourceSelectUIState();
        drawSamplePanelSelectUIState = new DrawSamplePanelSelectUIState(); 
        imagingRegionSelectUIState = new ImagingRegionSelectUIState();
        imagingRequestSelectUIState = new ImagingRequestSelectUIState();       

        stateMachine = new UIStateMachine(this, hudState);

        HideAllPanels();
    }

    public void UpdateUI()
    {
        stateMachine?.Tick();
         bool isOperatingRemoteMachine = 
        stateMachine.CurrentState == imagingRegionSelectUIState || 
        stateMachine.CurrentState == imagingRequestSelectUIState;

        if (!isOperatingRemoteMachine && stateMachine.CurrentState != hudState && contextPatient != null && contextPlayer != null)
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

    public void OpenHistoryCategories(PatientController patient) // NEW — replaces old direct entry
    {
        contextPatient = patient;
        stateMachine.ChangeState(historyCategorySelectUIState);
    }

    public void OpenHistorySystems(PatientController patient)
    {
        contextPatient = patient;
        stateMachine.ChangeState(historySystemSelectUIState);
    }

    public void OpenHistoryQuestionList(PatientController patient, string title, List<HistoryQuestionTemplate> questions) // NEW — single generic entry point
    {
        contextPatient = patient;
        contextQuestionListTitle = title;
        contextQuestionList = questions;
        stateMachine.ChangeState(historyQuestionSelectUIState);
    }

    public void OpenHistoryQuestions(PatientController patient, MedicalSystem system)
    {
        contextPatient = patient;
        contextSystem = system;
        stateMachine.ChangeState(historyQuestionSelectUIState);
    }

    // === NEW: Examination chart flow ===
    public void OpenExamSystems(PatientController patient)
    {
        contextPatient = patient;
        stateMachine.ChangeState(examSystemSelectUIState);
    }

    public void OpenExamTypes(PatientController patient, MedicalSystem system)
    {
        contextPatient = patient;
        contextSystem = system;
        stateMachine.ChangeState(examTypeSelectUIState);
    }

    public void OpenExamSites(PatientController patient, MedicalSystem system, ExamType type)
    {
        contextPatient = patient;
        contextSystem = system;
        contextExamType = type;
        stateMachine.ChangeState(examSiteSelectUIState);
    }

    public void OpenDrawSampleSources(PatientController patient, PlayerInventory inventory)
    {
        contextPatient = patient;
        contextPlayerInventory = inventory;
        stateMachine.ChangeState(drawSampleSourceSelectUIState);
    }

    public void OpenDrawSamplePanels(PatientController patient, PlayerInventory inventory, SampleSourceType source)
    {
        contextPatient = patient;
        contextPlayerInventory = inventory;
        contextSampleSource = source;
        stateMachine.ChangeState(drawSamplePanelSelectUIState);
    }

    public void OpenImagingRegionSelect(PatientController patient, ImagingModality modality)
    {
        Debug.Log("I am opening up imaging region select");
        contextPatient = patient;
        contextImagingModality = modality;
        stateMachine.ChangeState(imagingRegionSelectUIState);
    }

    public void OpenImagingRequestSelect(PatientController patient, BodyRegion region)
    {
        contextPatient = patient;
        contextImagingRegion = region;
        stateMachine.ChangeState(imagingRequestSelectUIState);
    }

    public void GoBack() => stateMachine.GoBack();
    public void CloseUI() => stateMachine.GoToRoot(hudState);

    public void HideAllPanels()
    {
        if (patientActionPanel != null) patientActionPanel.SetActive(false);
        if (stationSelectPanel != null) stationSelectPanel.SetActive(false);
        if (historyCategorySelectPanel != null) historyCategorySelectPanel.SetActive(false);
        if (historySystemSelectPanel != null) historySystemSelectPanel.SetActive(false);
        if (historyQuestionSelectPanel != null) historyQuestionSelectPanel.SetActive(false);
        if (examSystemSelectPanel != null) examSystemSelectPanel.SetActive(false);
        if (examTypeSelectPanel != null) examTypeSelectPanel.SetActive(false);
        if (examSiteSelectPanel != null) examSiteSelectPanel.SetActive(false);
        if (drawSampleSourceSelectPanel != null) drawSampleSourceSelectPanel.SetActive(false);
        if (drawSamplePanelSelectPanel != null) drawSamplePanelSelectPanel.SetActive(false);
        if (imagingRegionSelectPanel != null) imagingRegionSelectPanel.SetActive(false);   
        if (imagingRequestSelectPanel != null) imagingRequestSelectPanel.SetActive(false); 
    }

    public void ExaminationIconsToggle(bool isOpened)
    {
        Debug.Log(isOpened ? "I am toggling examination ON" : "I am toggling examination off");
    }
}