### Step 1: Set up the Editor Folder

In Unity, scripts that use `UnityEditor` namespace **will not compile** if they are in a normal folder.
1. In your Project window, create a new folder and name it exactly **`Editor`** (capital E).
2. Inside that `Editor` folder, create a new C# script named **`CaseCreatorWindow.cs`**.

### Step 2: The Editor Window Script

Paste this entire block of code into `CaseCreatorWindow.cs`. Read the comments to see what each section does!

```csharp
using UnityEngine;
using UnityEditor;
using System.IO;

public class CaseCreatorWindow : EditorWindow
{
    // =========================================================================
    // WINDOW SETUP & MENU ITEM
    // =========================================================================
    [MenuItem("DoNoHarm/Case Creator Hub")]
    public static void ShowWindow()
    {
        GetWindow<CaseCreatorWindow>("Case Creator Hub");
    }

    private void OnGUI()
    {
        DrawGlobalDatabaseLinks();
        EditorGUILayout.Space();
        DrawCaseFactory();
    }

    // =========================================================================
    // SECTION 1: GLOBAL DATABASE LINKS
    // =========================================================================
    private DifferentialDatabase diffDatabase;
    private LabTestDatabase labTestDatabase;
    private LabPanelDatabase labPanelDatabase; // Assuming you named it this

    private void DrawGlobalDatabaseLinks()
    {
        EditorGUILayout.LabelField("Global Dictionaries (Link Once)", EditorStyles.boldLabel);
        EditorGUI.indentLevel++;
        
        EditorGUI.BeginChangeCheck();
        diffDatabase = (DifferentialDatabase)EditorGUILayout.ObjectField("Differential DB", diffDatabase, typeof(DifferentialDatabase), false);
        labTestDatabase = (LabTestDatabase)EditorGUILayout.ObjectField("Lab Test DB", labTestDatabase, typeof(LabTestDatabase), false);
        // Add your Lab Panel DB here if you made one
        // labPanelDatabase = (LabPanelDatabase)EditorGUILayout.ObjectField("Lab Panel DB", labPanelDatabase, typeof(LabPanelDatabase), false);
        EditorGUI.EndChangeCheck();

        EditorGUI.indentLevel--;

        if (diffDatabase == null || labTestDatabase == null)
        {
            EditorGUILayout.HelpBox("Please link your Global Databases above before creating a case!", MessageType.Warning);
        }
        else
        {
            EditorGUILayout.HelpBox("Databases linked! Ready to create cases.", MessageType.Info);
        }
    }

    // =========================================================================
    // SECTION 2: THE CASE FACTORY
    // =========================================================================
    private string caseFolderName = "NewCase";
    private string caseTitle = "Case 001 - Abdominal Pain";
    private TriageUrgency urgency = TriageUrgency.Routine;
    
    // Patient Profile Fields
    private string patientName = "John Doe";
    private int patientAge = 30;
    private BiologicalSex patientSex = BiologicalSex.Male;
    private string chiefComplaint = "Stomach ache";

    // True Diagnosis Selection
    private int selectedDiffIndex = 0;
    private string[] diffNames = new string[] { "No Differentials Loaded" };

    private void DrawCaseFactory()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("New Case Factory", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        // Folder Setup
        EditorGUILayout.BeginHorizontal();
        caseFolderName = EditorGUILayout.TextField("Save Folder Name:", caseFolderName);
        if (GUILayout.Button("Create Folder", GUILayout.Width(100)))
        {
            CreateCaseFolder();
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();
        EditorGUI.DrawRect(EditorGUILayout.GetControlRect(false, 1), Color.gray);
        EditorGUILayout.Space();

        // Patient Profile Data
        EditorGUILayout.LabelField("1. Patient Profile Data", EditorStyles.miniBoldLabel);
        patientName = EditorGUILayout.TextField("Patient Name", patientName);
        patientAge = EditorGUILayout.IntField("Age", patientAge);
        patientSex = (BiologicalSex)EditorGUILayout.EnumPopup("Sex", patientSex);
        chiefComplaint = EditorGUILayout.TextField("Chief Complaint", chiefComplaint);

        EditorGUILayout.Space();

        // Condition Data
        EditorGUILayout.LabelField("2. Condition & Triage", EditorStyles.miniBoldLabel);
        caseTitle = EditorGUILayout.TextField("Condition Name", caseTitle);
        urgency = (TriageUrgency)EditorGUILayout.EnumPopup("Triage Urgency", urgency);

        // True Diagnosis Dropdown
        if (diffDatabase != null && diffDatabase.allDifferentials.Count > 0)
        {
            // Refresh names array
            diffNames = new string[diffDatabase.allDifferentials.Count];
            for (int i = 0; i < diffDatabase.allDifferentials.Count; i++)
            {
                diffNames[i] = diffDatabase.allDifferentials[i].diagnosisName;
            }

            EditorGUILayout.Space();
            selectedDiffIndex = EditorGUILayout.Popup("True Diagnosis", selectedDiffIndex, diffNames);
        }

        EditorGUILayout.Space();
        EditorGUI.DrawRect(EditorGUILayout.GetControlRect(false, 1), Color.gray);
        EditorGUILayout.Space();

        // The Magic Button
        if (GUILayout.Button("GENERATE CASE ASSETS", GUILayout.Height(40)))
        {
            if (diffDatabase == null) { Debug.LogError("Link Differential DB first!"); return; }
            GenerateCaseAssets();
        }
    }

    // =========================================================================
    // BACKEND LOGIC: FILE GENERATION & SCAFFOLDING
    // =========================================================================
    private void CreateCaseFolder()
    {
        string path = EditorUtility.SaveFolderPanel("Choose where to save Case", "Assets", caseFolderName);
        if (!string.IsNullOrEmpty(path))
        {
            // Convert absolute path to relative Unity path
            string relativePath = "Assets" + path.Substring(Application.dataPath.Length);
            
            if (!AssetDatabase.IsValidFolder(relativePath))
            {
                AssetDatabase.CreateFolder("Assets", path.Substring(Application.dataPath.Length + 1).Replace("/", "/"));
                // Simplified folder creation fix:
                string[] folders = path.Substring(Application.dataPath.Length + 1).Split('/');
                string currentPath = "Assets";
                foreach (string folder in folders)
                {
                    if (!AssetDatabase.IsValidFolder(currentPath + "/" + folder))
                    {
                        AssetDatabase.CreateFolder(currentPath, folder);
                    }
                    currentPath += "/" + folder;
                }
            }
            caseFolderName = relativePath;
            AssetDatabase.Refresh();
        }
    }

    private void GenerateCaseAssets()
    {
        // 1. Create Patient Profile
        PatientProfile profile = ScriptableObject.CreateInstance<PatientProfile>();
        profile.patientName = patientName;
        profile.age = patientAge;
        profile.sex = patientSex;
        profile.chiefComplaint = chiefComplaint;
        // Initialize lists so they show up empty, not null
        profile.knownAllergies = new System.Collections.Generic.List<string>();
        profile.pastMedicalHistory = new System.Collections.Generic.List<string>();
        profile.currentHomeMedications = new System.Collections.Generic.List<HomeMedication>();

        // 2. Create Patient Condition
        PatientCondition condition = ScriptableObject.CreateInstance<PatientCondition>();
        condition.conditionName = caseTitle;
        condition.urgency = urgency;
        condition.trueDiagnosis = diffDatabase.allDifferentials[selectedDiffIndex];
        condition.stages = new System.Collections.Generic.List<DiseaseStage>();

        // 3. Save Assets
        string profilePath = Path.Combine(caseFolderName, patientName.Replace(" ", "") + "_Profile.asset");
        string conditionPath = Path.Combine(caseFolderName, caseTitle.Replace(" ", "") + "_Condition.asset");

        AssetDatabase.CreateAsset(profile, profilePath);
        AssetDatabase.CreateAsset(condition, conditionPath);

        // 4. Scaffold the first Disease Stage automatically!
        AddNewStageToCondition(condition);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // 5. Ping the condition so it opens in the inspector
        EditorGUIUtility.PingObject(condition);
        
        Debug.Log($"<color=cyan>Case Created Successfully at {caseFolderName}</color>");
    }

    /// <summary>
    /// This is the magic method. It adds a stage with all lists pre-initialized 
    /// so you don't have to click '+' 50 times in the inspector.
    /// </summary>
    private void AddNewStageToCondition(PatientCondition condition)
    {
        DiseaseStage newStage = new DiseaseStage
        {
            stageName = "Stage " + (condition.stages.Count),
            durationInSeconds = 120f,
            heartRate = 75,
            systolicBP = 120,
            diastolicBP = 80,
            oxygenSaturation = 98f,
            temperature = 37.0f,
            respiratoryRate = 16,
            
            // PRE-INITIALIZE THE LISTS! This is what makes it UI friendly.
            examinationClues = new System.Collections.Generic.List<ExaminationClue>(),
            labResults = new System.Collections.Generic.List<LabResult>(),
            panelResults = new System.Collections.Generic.List<LabPanelResult>(),
            availableInterventions = new System.Collections.Generic.List<StageIntervention>()
        };

        condition.stages.Add(newStage);
        
        // Mark the asset as dirty so Unity knows to save the new stage
        EditorUtility.SetDirty(condition);
    }
}
```

### Step 3: How to Use It (Your New Workflow)

1. **Open the Window:** In Unity, look at the very top menu bar. Click **`DoNoHarm`** -> **`Case Creator Hub`**. (It will dock like your Console or Inspector).
2. **Link Databases:** At the top, drag your `GlobalDifferentialDB` and `GlobalLabDB` into the slots. You only do this once per session.
3. **Create a Folder:** Click "Create Folder" and make a folder in your `Assets/` directory called something like `Cases/Case001_Appendicitis`.
4. **Fill out the Form:** Type in the patient's name, age, chief complaint, and select the True Diagnosis from the dropdown.
5. **Hit Generate:** Click the big blue `GENERATE CASE ASSETS` button.

### What just happened? (The Magic)

If you look in your Project window, two files were instantly created:
1. A `PatientProfile` fully filled out with your text, and with empty lists ready for you to add allergies.
2. A `PatientCondition` linked to the correct Differential.

**Most importantly:** Look at the `PatientCondition` in the Inspector. It **already has one Disease Stage** inside it. And if you unfold that stage, the `Examination Clues`, `Lab Results`, `Panel Results`, and `Interventions` lists are **already there and empty**. 

Normally, Unity makes you click the `+` button on 4 different lists before you can even start typing. This window skips that entirely. Now you can just unfold "Examination Clues", click `+`, and start dragging your Global Lab Tests or typing findings immediately.

Go play with it! Try generating a blank case and see how fast you can fill out the data in the Inspector using the clean architecture we built. Let me know when you're ready for Step 12!