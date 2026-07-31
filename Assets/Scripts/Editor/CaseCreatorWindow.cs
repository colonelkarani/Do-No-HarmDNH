// using UnityEngine;
// using UnityEditor;
// using System.IO;

// public class CaseCreatorWindow : EditorWindow
// {
//     // =========================================================================
//     // WINDOW SETUP & MENU ITEM
//     // =========================================================================
//     [MenuItem("DoNoHarm/Case Creator Hub")]
//     public static void ShowWindow()
//     {
//         GetWindow<CaseCreatorWindow>("Case Creator Hub");
//     }

//     private void OnGUI()
//     {
//         DrawGlobalDatabaseLinks();
//         EditorGUILayout.Space();
//         DrawCaseFactory();
//     }

//     // =========================================================================
//     // SECTION 1: GLOBAL DATABASE LINKS
//     // =========================================================================
//     private DifferentialDatabase diffDatabase;
//     private LabTestDatabase labTestDatabase;
//     private LabPanelDatabase labPanelDatabase; // Assuming you named it this

//     private void DrawGlobalDatabaseLinks()
//     {
//         EditorGUILayout.LabelField("Global Dictionaries (Link Once)", EditorStyles.boldLabel);
//         EditorGUI.indentLevel++;
        
//         EditorGUI.BeginChangeCheck();
//         diffDatabase = (DifferentialDatabase)EditorGUILayout.ObjectField("Differential DB", diffDatabase, typeof(DifferentialDatabase), false);
//         labTestDatabase = (LabTestDatabase)EditorGUILayout.ObjectField("Lab Test DB", labTestDatabase, typeof(LabTestDatabase), false);
//         // Add your Lab Panel DB here if you made one
//          labPanelDatabase = (LabPanelDatabase)EditorGUILayout.ObjectField("Lab Panel DB", labPanelDatabase, typeof(LabPanelDatabase), false);
//         EditorGUI.EndChangeCheck();

//         EditorGUI.indentLevel--;

//         if (diffDatabase == null || labTestDatabase == null)
//         {
//             EditorGUILayout.HelpBox("Please link your Global Databases above before creating a case!", MessageType.Warning);
//         }
//         else
//         {
//             EditorGUILayout.HelpBox("Databases linked! Ready to create cases.", MessageType.Info);
//         }
//     }

//     // =========================================================================
//     // SECTION 2: THE CASE FACTORY
//     // =========================================================================
//     private string caseFolderName = "NewCase";
//     private string caseTitle = "Case 001 - Abdominal Pain";
//     private TriageUrgency urgency = TriageUrgency.Routine;
    
//     // Patient Profile Fields
//     private string patientName = "John Doe";
//     private int patientAge = 30;
//     private BiologicalSex patientSex = BiologicalSex.Male;
//     private string chiefComplaint = "Stomach ache";

//     // True Diagnosis Selection
//     private int selectedDiffIndex = 0;
//     private string[] diffNames = new string[] { "No Differentials Loaded" };

//     private void DrawCaseFactory()
//     {
//         EditorGUILayout.Space();
//         EditorGUILayout.LabelField("New Case Factory", EditorStyles.boldLabel);
//         EditorGUILayout.Space();

//         // Folder Setup
//         EditorGUILayout.BeginHorizontal();
//         caseFolderName = EditorGUILayout.TextField("Save Folder Name:", caseFolderName);
//         if (GUILayout.Button("Create Folder", GUILayout.Width(100)))
//         {
//             CreateCaseFolder();
//         }
//         EditorGUILayout.EndHorizontal();

//         EditorGUILayout.Space();
//         EditorGUI.DrawRect(EditorGUILayout.GetControlRect(false, 1), Color.gray);
//         EditorGUILayout.Space();

//         // Patient Profile Data
//         EditorGUILayout.LabelField("1. Patient Profile Data", EditorStyles.miniBoldLabel);
//         patientName = EditorGUILayout.TextField("Patient Name", patientName);
//         patientAge = EditorGUILayout.IntField("Age", patientAge);
//         patientSex = (BiologicalSex)EditorGUILayout.EnumPopup("Sex", patientSex);
//         chiefComplaint = EditorGUILayout.TextField("Chief Complaint", chiefComplaint);

//         EditorGUILayout.Space();

//         // Condition Data
//         EditorGUILayout.LabelField("2. Condition & Triage", EditorStyles.miniBoldLabel);
//         caseTitle = EditorGUILayout.TextField("Condition Name", caseTitle);
//         urgency = (TriageUrgency)EditorGUILayout.EnumPopup("Triage Urgency", urgency);

//         // True Diagnosis Dropdown
//         if (diffDatabase != null && diffDatabase.allDifferentials.Count > 0)
//         {
//             // Refresh names array
//             diffNames = new string[diffDatabase.allDifferentials.Count];
//                         for (int i = 0; i < diffDatabase.allDifferentials.Count; i++)
//             {
//                 // Safety check: Skip empty slots in the database list
//                 if (diffDatabase.allDifferentials[i] != null)
//                 {
//                     diffNames[i] = diffDatabase.allDifferentials[i].diagnosisName;
//                 }
//                 else
//                 {
//                     diffNames[i] = "MISSING ASSET (Fix in Database)";
//                 }
//             }

//             EditorGUILayout.Space();
//             selectedDiffIndex = EditorGUILayout.Popup("True Diagnosis", selectedDiffIndex, diffNames);
//         }

//         EditorGUILayout.Space();
//         EditorGUI.DrawRect(EditorGUILayout.GetControlRect(false, 1), Color.gray);
//         EditorGUILayout.Space();

//         // The Magic Button
//         if (GUILayout.Button("GENERATE CASE ASSETS", GUILayout.Height(40)))
//         {
//             if (diffDatabase == null) { Debug.LogError("Link Differential DB first!"); return; }
//             GenerateCaseAssets();
//         }
//     }

//     // =========================================================================
//     // BACKEND LOGIC: FILE GENERATION & SCAFFOLDING
//     // =========================================================================
//     private void CreateCaseFolder()
//     {
//         string path = EditorUtility.SaveFolderPanel("Choose where to save Case", "Assets", caseFolderName);
//         if (!string.IsNullOrEmpty(path))
//         {
//             // Convert absolute path to relative Unity path
//             string relativePath = "Assets" + path.Substring(Application.dataPath.Length);
            
//             if (!AssetDatabase.IsValidFolder(relativePath))
//             {
//                 AssetDatabase.CreateFolder("Assets", path.Substring(Application.dataPath.Length + 1).Replace("/", "/"));
//                 // Simplified folder creation fix:
//                 string[] folders = path.Substring(Application.dataPath.Length + 1).Split('/');
//                 string currentPath = "Assets";
//                 foreach (string folder in folders)
//                 {
//                     if (!AssetDatabase.IsValidFolder(currentPath + "/" + folder))
//                     {
//                         AssetDatabase.CreateFolder(currentPath, folder);
//                     }
//                     currentPath += "/" + folder;
//                 }
//             }
//             caseFolderName = relativePath;
//             AssetDatabase.Refresh();
//         }
//     }

//     private void GenerateCaseAssets()
//     {
//         // 1. Create Patient Profile
//         PatientProfile profile = ScriptableObject.CreateInstance<PatientProfile>();
//         profile.patientName = patientName;
//         profile.age = patientAge;
//         profile.sex = patientSex;
//         profile.chiefComplaint = chiefComplaint;
//         // Initialize lists so they show up empty, not null
//         profile.knownAllergies = new System.Collections.Generic.List<string>();
//         profile.pastMedicalHistory = new System.Collections.Generic.List<string>();
//         profile.currentHomeMedications = new System.Collections.Generic.List<HomeMedication>();

//         // 2. Create Patient Condition
//         PatientCondition condition = ScriptableObject.CreateInstance<PatientCondition>();
//         condition.conditionName = caseTitle;
//         condition.urgency = urgency;
//         condition.trueDiagnosis = diffDatabase.allDifferentials[selectedDiffIndex];
//         condition.stages = new System.Collections.Generic.List<DiseaseStage>();

//         // 3. Save Assets
//         string profilePath = Path.Combine(caseFolderName, patientName.Replace(" ", "") + "_Profile.asset");
//         string conditionPath = Path.Combine(caseFolderName, caseTitle.Replace(" ", "") + "_Condition.asset");

//         AssetDatabase.CreateAsset(profile, profilePath);
//         AssetDatabase.CreateAsset(condition, conditionPath);

//         // 4. Scaffold the first Disease Stage automatically!
//         AddNewStageToCondition(condition);

//         AssetDatabase.SaveAssets();
//         AssetDatabase.Refresh();

//         // 5. Ping the condition so it opens in the inspector
//         EditorGUIUtility.PingObject(condition);
        
//         Debug.Log($"<color=cyan>Case Created Successfully at {caseFolderName}</color>");
//     }

//     /// <summary>
//     /// This is the magic method. It adds a stage with all lists pre-initialized 
//     /// so you don't have to click '+' 50 times in the inspector.
//     /// </summary>
//     private void AddNewStageToCondition(PatientCondition condition)
//     {
//         DiseaseStage newStage = new DiseaseStage
//         {
//             stageName = "Stage " + (condition.stages.Count),
//             durationInSeconds = 120f,
//             heartRate = 75,
//             systolicBP = 120,
//             diastolicBP = 80,
//             oxygenSaturation = 98f,
//             temperature = 37.0f,
//             respiratoryRate = 16,
            
//             // PRE-INITIALIZE THE LISTS! This is what makes it UI friendly.
//             examinationClues = new System.Collections.Generic.List<ExaminationClue>(),
//             labResults = new System.Collections.Generic.List<LabResult>(),
//             panelResults = new System.Collections.Generic.List<LabPanelResult>(),
//             availableInterventions = new System.Collections.Generic.List<StageIntervention>()
//         };

//         condition.stages.Add(newStage);
        
//         // Mark the asset as dirty so Unity knows to save the new stage
//         EditorUtility.SetDirty(condition);
//     }
// }