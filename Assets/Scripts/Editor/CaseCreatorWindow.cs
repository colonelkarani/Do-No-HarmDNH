#if UNITY_EDITOR
// ============================================================================
// CaseCreatorWindow.cs
// ============================================================================
// A single-window authoring tool for the whole DNH case pipeline. Operates on
// a PatientCaseDatabase asset (the same one PatientSpawner reads from), so
// every case you author here is immediately spawnable with no extra wiring.
//
// ASSUMPTIONS: this file compiles against the following types already present
// in your project: PatientCaseDatabase, CaseDefinition, PatientCondition,
// PatientProfile, PatientStage, HistoryClue, ExaminationClue, LabResult,
// LabPanelResult, ComponentResult, BedsideTestResult, ImagingResult,
// DifferentialData, AllergenData, ItemData, HistoryQuestionTemplate,
// ExaminationTemplate, LabTestTemplate, LabPanelTemplate,
// ImagingRequestTemplate, BedsideTestData, InterventionData,
// DrugInteractionRule, DiseaseStageTemplate, SampleCollectionKit,
// TriageUrgency, BiologicalSex, LabDiscipline.
//
// Fields on opaque template types (DiseaseStageTemplate, HistoryQuestionTemplate,
// ExaminationTemplate, LabTestTemplate, LabPanelTemplate, ImagingRequestTemplate)
// are never assumed here — this window only ever references THOSE types via
// ObjectField (pick which asset), never edits their internals. Editing a
// template's own fields still happens in Unity's normal Inspector after
// selecting it (the Vocabulary tab's "Ping" button gets you there fast).
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class CaseCreatorWindow : EditorWindow
{
    private enum Tab { Cases, Profiles, Vocabulary, Validate }
    private Tab currentTab = Tab.Cases;

    private const string PrefsKey_DatabasePath = "DNH_CaseCreator_DatabasePath";
    private const string DefaultCaseFolder = "Assets/Data/Cases";
    private const string DefaultVocabFolder = "Assets/Data";

    private PatientCaseDatabase caseDatabase;
    private int selectedCaseIndex = -1;

    private string caseSearchFilter = "";
    private Vector2 caseListScroll, caseEditorScroll, profileListScroll, profileEditorScroll, vocabScroll, validateScroll;

    private PatientProfile selectedStandaloneProfile;

    private readonly Dictionary<string, bool> foldouts = new Dictionary<string, bool>();
    private readonly List<string> validationIssues = new List<string>();
    private readonly List<UnityEngine.Object> validationTargets = new List<UnityEngine.Object>();

    // ------------------------------------------------------------------
    // Vocabulary type registry — every Tier-1 "reusable" asset type.
    // Add an entry here and it automatically appears in the Vocabulary tab
    // with count, browse list, and one-click creation. This is the single
    // place to touch if you add a new global content type later.
    // ------------------------------------------------------------------
    private static readonly (string label, Type type, string folder)[] VocabTypes =
    {
        ("Allergens",            typeof(AllergenData),           "Assets/Data/Allergens"),
        ("Items",                typeof(ItemData),                "Assets/Data/Items"),
        ("History Questions",    typeof(HistoryQuestionTemplate), "Assets/Data/History"),
        ("Examinations",         typeof(ExaminationTemplate),     "Assets/Data/Examinations"),
        ("Lab Tests",            typeof(LabTestTemplate),         "Assets/Data/Labs/Tests"),
        ("Lab Panels",           typeof(LabPanelTemplate),        "Assets/Data/Labs/Panels"),
        ("Sample Collection Kits", typeof(SampleCollectionKit),   "Assets/Data/Labs/Kits"),
        ("Imaging Requests",     typeof(ImagingRequestTemplate),  "Assets/Data/Imaging"),
        ("Bedside Tests",        typeof(BedsideTestData),         "Assets/Data/Bedside"),
        ("Bedside Components",   typeof(BedsideComponentTemplate), "Assets/Data/Bedside/Components"),
        ("Interventions",        typeof(InterventionData),        "Assets/Data/Interventions"),
        ("Drug Interaction Rules", typeof(DrugInteractionRule),   "Assets/Data/Interventions/Rules"),
        ("Differentials",        typeof(DifferentialData),        "Assets/Data/Differentials"),
        ("Disease Stage Templates", typeof(DiseaseStageTemplate), "Assets/Data/StageTemplates"),
    };

    [MenuItem("DoNoHarm/Case Creator")]
    public static void Open()
    {
        var window = GetWindow<CaseCreatorWindow>("Case Creator");
        window.minSize = new Vector2(980, 620);
    }

    private void OnEnable()
    {
        string savedPath = EditorPrefs.GetString(PrefsKey_DatabasePath, "");
        if (!string.IsNullOrEmpty(savedPath))
            caseDatabase = AssetDatabase.LoadAssetAtPath<PatientCaseDatabase>(savedPath);
    }

    private void OnGUI()
    {
        DrawHeader();

        if (caseDatabase == null)
        {
            DrawNoDatabaseState();
            return;
        }

        EditorGUILayout.Space(4);
        DrawTabBar();
        EditorGUILayout.Space(4);

        switch (currentTab)
        {
            case Tab.Cases: DrawCasesTab(); break;
            case Tab.Profiles: DrawProfilesTab(); break;
            case Tab.Vocabulary: DrawVocabularyTab(); break;
            case Tab.Validate: DrawValidateTab(); break;
        }
    }

    // ====================================================================
    // HEADER / DATABASE SELECTION
    // ====================================================================

    private void DrawHeader()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        GUILayout.Label("Case Database:", GUILayout.Width(100));

        var newDb = (PatientCaseDatabase)EditorGUILayout.ObjectField(caseDatabase, typeof(PatientCaseDatabase), false, GUILayout.Width(300));
        if (newDb != caseDatabase)
        {
            caseDatabase = newDb;
            selectedCaseIndex = -1;
            EditorPrefs.SetString(PrefsKey_DatabasePath, caseDatabase != null ? AssetDatabase.GetAssetPath(caseDatabase) : "");
        }

        GUILayout.FlexibleSpace();

        if (GUILayout.Button("💾 Save All", EditorStyles.toolbarButton, GUILayout.Width(90)))
            AssetDatabase.SaveAssets();

        EditorGUILayout.EndHorizontal();
    }

    private void DrawNoDatabaseState()
    {
        EditorGUILayout.Space(40);
        EditorGUILayout.HelpBox(
            "No Case Database assigned. Assign an existing PatientCaseDatabase above, " +
            "or create a new one below to get started.",
            MessageType.Info);

        if (GUILayout.Button("Create New Case Database", GUILayout.Height(28), GUILayout.Width(240)))
        {
            EnsureFolder(DefaultVocabFolder);
            var db = ScriptableObject.CreateInstance<PatientCaseDatabase>();
            string path = AssetDatabase.GenerateUniqueAssetPath($"{DefaultVocabFolder}/GlobalCaseDB.asset");
            AssetDatabase.CreateAsset(db, path);
            AssetDatabase.SaveAssets();
            caseDatabase = db;
            EditorPrefs.SetString(PrefsKey_DatabasePath, path);
        }
    }

    private void DrawTabBar()
    {
        currentTab = (Tab)GUILayout.Toolbar((int)currentTab, new[] { "Cases", "Profiles", "Vocabulary", "Validate" });
    }

    // ====================================================================
    // CASES TAB
    // ====================================================================

    private void DrawCasesTab()
    {
        EditorGUILayout.BeginHorizontal();

        // ---- Left: case list ----
        EditorGUILayout.BeginVertical(GUILayout.Width(280));
        DrawCaseListPanel();
        EditorGUILayout.EndVertical();

        GUILayout.Space(4);
        EditorGUILayout.BeginVertical(GUI.skin.box);

        // ---- Right: selected case editor ----
        if (selectedCaseIndex >= 0 && selectedCaseIndex < caseDatabase.allCases.Count)
            DrawCaseEditorPanel(caseDatabase.allCases[selectedCaseIndex], selectedCaseIndex);
        else
            EditorGUILayout.HelpBox("Select a case on the left, or create a new one.", MessageType.None);

        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();
    }

    private void DrawCaseListPanel()
    {
        EditorGUILayout.LabelField("Cases", EditorStyles.boldLabel);
        caseSearchFilter = EditorGUILayout.TextField(caseSearchFilter, EditorStyles.toolbarSearchField);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("+ New Case"))
            CreateNewCase();
        if (GUILayout.Button("⧉ Duplicate") && selectedCaseIndex >= 0)
            DuplicateCase(selectedCaseIndex);
        EditorGUILayout.EndHorizontal();

        if (selectedCaseIndex >= 0 && GUILayout.Button("✕ Remove Selected From Database"))
        {
            if (EditorUtility.DisplayDialog("Remove Case",
                "Remove this case from the database? The underlying Condition/Profile assets are NOT deleted from disk.",
                "Remove", "Cancel"))
            {
                Undo.RecordObject(caseDatabase, "Remove Case");
                caseDatabase.allCases.RemoveAt(selectedCaseIndex);
                EditorUtility.SetDirty(caseDatabase);
                selectedCaseIndex = -1;
            }
        }

        EditorGUILayout.Space(4);
        caseListScroll = EditorGUILayout.BeginScrollView(caseListScroll);

        for (int i = 0; i < caseDatabase.allCases.Count; i++)
        {
            var def = caseDatabase.allCases[i];
            string label = def.condition != null && !string.IsNullOrEmpty(def.condition.conditionName)
                ? def.condition.conditionName
                : "(unnamed case)";

            if (!string.IsNullOrEmpty(caseSearchFilter) &&
                label.IndexOf(caseSearchFilter, StringComparison.OrdinalIgnoreCase) < 0)
                continue;

            string urgencyTag = def.condition != null ? $"  [{def.condition.urgency}]" : "";
            bool hasIssue = QuickHasIssue(def);
            GUIStyle style = new GUIStyle(EditorStyles.label);
            if (hasIssue) style.normal.textColor = new Color(0.85f, 0.5f, 0.2f);

            EditorGUILayout.BeginHorizontal(i == selectedCaseIndex ? "SelectionRect" : GUIStyle.none);
            if (GUILayout.Button((hasIssue ? "⚠ " : "") + label + urgencyTag, style))
                selectedCaseIndex = i;
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();
    }

    private bool QuickHasIssue(CaseDefinition def)
    {
        if (def.condition == null || def.profile == null) return true;
        if (def.condition.stages == null || def.condition.stages.Count == 0) return true;
        if (def.compatibleModels == null || def.compatibleModels.Count == 0) return true;
        return false;
    }

    private void DrawCaseEditorPanel(CaseDefinition def, int index)
    {
        caseEditorScroll = EditorGUILayout.BeginScrollView(caseEditorScroll);

        EditorGUILayout.LabelField("Case Definition", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        def.profile = (PatientProfile)EditorGUILayout.ObjectField("Profile", def.profile, typeof(PatientProfile), false);
        if (def.profile != null && GUILayout.Button("Ping", GUILayout.Width(45))) EditorGUIUtility.PingObject(def.profile);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        def.condition = (PatientCondition)EditorGUILayout.ObjectField("Condition", def.condition, typeof(PatientCondition), false);
        if (def.condition != null && GUILayout.Button("Ping", GUILayout.Width(45))) EditorGUIUtility.PingObject(def.condition);
        EditorGUILayout.EndHorizontal();

        if (def.condition == null)
        {
            EditorGUILayout.HelpBox("Assign or create a PatientCondition to continue authoring this case.", MessageType.Warning);
            EditorGUILayout.EndScrollView();
            return;
        }

        EditorGUILayout.Space(8);
        DrawFoldout("compatibleModels_" + index, "Compatible Character Models", () =>
        {
            EditorGUILayout.HelpBox(
                "Each entry must already be a full patient prefab (PatientController, PatientVitalsController, " +
                "NavMeshAgent, Rigidbody, PatientInteract, PatientExamViewpoints) with condition/profile left EMPTY " +
                "— those get assigned at spawn time.", MessageType.None);

            for (int i = 0; i < def.compatibleModels.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                var model = def.compatibleModels[i];
                def.compatibleModels[i] = (GameObject)EditorGUILayout.ObjectField(model, typeof(GameObject), false);

                if (def.compatibleModels[i] != null && def.compatibleModels[i].GetComponent<PatientController>() == null)
                    EditorGUILayout.LabelField("⚠ no PatientController", GUILayout.Width(130));

                if (GUILayout.Button("✕", GUILayout.Width(22)))
                {
                    Undo.RecordObject(caseDatabase, "Remove Model");
                    def.compatibleModels.RemoveAt(i);
                    EditorUtility.SetDirty(caseDatabase);
                    EditorGUILayout.EndHorizontal();
                    return;
                }
                EditorGUILayout.EndHorizontal();
            }
            if (GUILayout.Button("+ Add Model", GUILayout.Width(120)))
            {
                Undo.RecordObject(caseDatabase, "Add Model");
                def.compatibleModels.Add(null);
                EditorUtility.SetDirty(caseDatabase);
            }
        });

        EditorGUILayout.Space(8);
        DrawConditionEditor(def.condition, index);

        EditorGUILayout.EndScrollView();
    }

    private void DrawConditionEditor(PatientCondition condition, int caseIndex)
    {
        Undo.RecordObject(condition, "Edit Case");

        EditorGUILayout.LabelField("Condition Details", EditorStyles.boldLabel);
        condition.conditionName = EditorGUILayout.TextField("Condition Name", condition.conditionName);
        condition.urgency = (TriageUrgency)EditorGUILayout.EnumPopup("Urgency", condition.urgency);

        int maxStageIndex = Mathf.Max(0, condition.stages.Count - 1);
        condition.startingStageIndex = EditorGUILayout.IntSlider("Starting Stage Index", condition.startingStageIndex, 0, maxStageIndex);
        if (condition.stages.Count == 0)
            EditorGUILayout.HelpBox("No stages authored yet — add at least one below.", MessageType.Warning);

        EditorGUILayout.Space(6);
        DrawFoldout("trueDiag_" + caseIndex, $"True Diagnoses ({condition.trueDiagnoses.Count})", () =>
        {
            DrawObjectRefList(condition.trueDiagnoses, "True Diagnosis");
        });

        DrawFoldout("poolDiag_" + caseIndex, $"Differential Pool Shown To Player ({condition.caseSpecificDifferentials.Count})", () =>
        {
            var missing = condition.trueDiagnoses.Where(d => d != null && !condition.caseSpecificDifferentials.Contains(d)).ToList();
            if (missing.Count > 0)
            {
                EditorGUILayout.HelpBox($"{missing.Count} true diagnosis(es) missing from the visible pool — the player could never select them.", MessageType.Error);
                if (GUILayout.Button("Sync Missing True Diagnoses Into Pool"))
                {
                    condition.caseSpecificDifferentials.AddRange(missing);
                    EditorUtility.SetDirty(condition);
                }
            }
            DrawObjectRefList(condition.caseSpecificDifferentials, "Differential");
        });

        EditorGUILayout.Space(8);
        DrawStagesEditor(condition, caseIndex);

        EditorUtility.SetDirty(condition);
    }

    private void DrawStagesEditor(PatientCondition condition, int caseIndex)
    {
        EditorGUILayout.LabelField($"Stages ({condition.stages.Count})", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Lay stages out in a single line from healed (low index) to worst/fatal (high index). " +
            "WorsensCondition/ImprovesCondition without an explicit target stage move ±1 index.", MessageType.None);

        for (int i = 0; i < condition.stages.Count; i++)
        {
            var stage = condition.stages[i];
            string key = $"stage_{caseIndex}_{i}";
            string header = $"[{i}] {(stage.template != null ? stage.template.name : "(no template assigned)")}";

            EditorGUILayout.BeginVertical(GUI.skin.box);
            EditorGUILayout.BeginHorizontal();
            foldouts[key] = EditorGUILayout.Foldout(foldouts.TryGetValue(key, out var open) && open, header, true);
            GUILayout.FlexibleSpace();
            GUI.enabled = i > 0;
            if (GUILayout.Button("↑", GUILayout.Width(24))) { (condition.stages[i - 1], condition.stages[i]) = (condition.stages[i], condition.stages[i - 1]); }
            GUI.enabled = i < condition.stages.Count - 1;
            if (GUILayout.Button("↓", GUILayout.Width(24))) { (condition.stages[i + 1], condition.stages[i]) = (condition.stages[i], condition.stages[i + 1]); }
            GUI.enabled = true;
            if (GUILayout.Button(new GUIContent("⧉", "Duplicate this stage"), GUILayout.Width(24)))
            {
                condition.stages.Insert(i + 1, CloneStage(stage));
                EditorUtility.SetDirty(condition);
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                break;
            }
            if (GUILayout.Button("✕", GUILayout.Width(24)))
            {
                condition.stages.RemoveAt(i);
                EditorUtility.SetDirty(condition);
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                break;
            }
            EditorGUILayout.EndHorizontal();

            if (foldouts[key])
            {
                EditorGUI.indentLevel++;
                stage.template = (DiseaseStageTemplate)EditorGUILayout.ObjectField("Stage Template", stage.template, typeof(DiseaseStageTemplate), false);
                stage.bedsideNormalRangeKey = EditorGUILayout.TextField("Bedside Normal Range Key", stage.bedsideNormalRangeKey);

                DrawFoldout(key + "_hist", $"History Clues ({stage.historyClues.Count})", () => DrawHistoryClues(stage));
                DrawFoldout(key + "_exam", $"Examination Clues ({stage.examinationClues.Count})", () => DrawExamClues(stage));
                DrawFoldout(key + "_lab", $"Individual Lab Results ({stage.labResults.Count})", () => DrawLabResults(stage));
                DrawFoldout(key + "_panel", $"Panel Results ({stage.panelResults.Count})", () => DrawPanelResults(stage));
                DrawFoldout(key + "_bed", $"Authored Bedside Results ({stage.authoredBedsideResults.Count})", () => DrawBedsideResults(stage));
                DrawFoldout(key + "_img", $"Imaging Results ({stage.imagingResults.Count})", () => DrawImagingResults(stage));

                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndVertical();
        }

        if (GUILayout.Button("+ Add Stage", GUILayout.Height(24)))
        {
            condition.stages.Add(new PatientStage());
            EditorUtility.SetDirty(condition);
        }
    }

    // ---- per-stage sub-list editors (fields are fully known from PatientCondition.cs) ----

    private void DrawHistoryClues(PatientStage stage)
    {
        for (int i = 0; i < stage.historyClues.Count; i++)
        {
            var clue = stage.historyClues[i];
            EditorGUILayout.BeginVertical(GUI.skin.box);
            clue.questionTemplate = (HistoryQuestionTemplate)EditorGUILayout.ObjectField("Question", clue.questionTemplate, typeof(HistoryQuestionTemplate), false);
            clue.patientAnswerText = EditorGUILayout.TextField("Patient Answer", clue.patientAnswerText);
            clue.chartNote = EditorGUILayout.TextField("Chart Note (optional)", clue.chartNote);
            clue.isCriticalRedFlag = EditorGUILayout.Toggle("Critical Red Flag", clue.isCriticalRedFlag);
            if (GUILayout.Button("Remove", GUILayout.Width(80))) { stage.historyClues.RemoveAt(i); EditorGUILayout.EndVertical(); return; }
            EditorGUILayout.EndVertical();
        }
        if (GUILayout.Button("+ Add History Clue")) stage.historyClues.Add(new HistoryClue());
    }

    private void DrawExamClues(PatientStage stage)
    {
        for (int i = 0; i < stage.examinationClues.Count; i++)
        {
            var clue = stage.examinationClues[i];
            EditorGUILayout.BeginVertical(GUI.skin.box);
            clue.examTemplate = (ExaminationTemplate)EditorGUILayout.ObjectField("Site", clue.examTemplate, typeof(ExaminationTemplate), false);
            clue.positiveFindingText = EditorGUILayout.TextField("Positive Finding", clue.positiveFindingText);
            clue.isCriticalFinding = EditorGUILayout.Toggle("Critical Finding", clue.isCriticalFinding);
            clue.auscultationAudio = (AudioClip)EditorGUILayout.ObjectField("Auscultation Audio", clue.auscultationAudio, typeof(AudioClip), false);
            clue.visualEvidence = (Sprite)EditorGUILayout.ObjectField("Visual Evidence", clue.visualEvidence, typeof(Sprite), false);
            if (GUILayout.Button("Remove", GUILayout.Width(80))) { stage.examinationClues.RemoveAt(i); EditorGUILayout.EndVertical(); return; }
            EditorGUILayout.EndVertical();
        }
        if (GUILayout.Button("+ Add Examination Clue")) stage.examinationClues.Add(new ExaminationClue());
    }

    private void DrawLabResults(PatientStage stage)
    {
        for (int i = 0; i < stage.labResults.Count; i++)
        {
            var r = stage.labResults[i];
            EditorGUILayout.BeginVertical(GUI.skin.box);
            r.discipline = (LabDiscipline)EditorGUILayout.EnumPopup("Discipline", r.discipline);
            r.testTemplate = (LabTestTemplate)EditorGUILayout.ObjectField("Test", r.testTemplate, typeof(LabTestTemplate), false);
            r.patientValue = EditorGUILayout.TextField("Value", r.patientValue);
            r.isAbnormal = EditorGUILayout.Toggle("Abnormal", r.isAbnormal);
            r.autoInterpretation = EditorGUILayout.TextField("Interpretation", r.autoInterpretation);
            r.imagingResult = (Sprite)EditorGUILayout.ObjectField("Image (optional)", r.imagingResult, typeof(Sprite), false);
            r.imageCaption = EditorGUILayout.TextField("Image Caption", r.imageCaption);
            if (GUILayout.Button("Remove", GUILayout.Width(80))) { stage.labResults.RemoveAt(i); EditorGUILayout.EndVertical(); return; }
            EditorGUILayout.EndVertical();
        }
        if (GUILayout.Button("+ Add Lab Result")) stage.labResults.Add(new LabResult());
    }

    private void DrawPanelResults(PatientStage stage)
    {
        for (int i = 0; i < stage.panelResults.Count; i++)
        {
            var p = stage.panelResults[i];
            EditorGUILayout.BeginVertical(GUI.skin.box);
            p.panelTemplate = (LabPanelTemplate)EditorGUILayout.ObjectField("Panel", p.panelTemplate, typeof(LabPanelTemplate), false);

            EditorGUILayout.LabelField($"Components ({p.componentResults.Count})");
            EditorGUI.indentLevel++;
            for (int c = 0; c < p.componentResults.Count; c++)
            {
                var comp = p.componentResults[c];
                EditorGUILayout.BeginVertical("HelpBox");
                comp.componentTemplate = (LabTestTemplate)EditorGUILayout.ObjectField("Component", comp.componentTemplate, typeof(LabTestTemplate), false);
                comp.patientValue = EditorGUILayout.TextField("Value", comp.patientValue);
                comp.isAbnormal = EditorGUILayout.Toggle("Abnormal", comp.isAbnormal);
                comp.autoInterpretation = EditorGUILayout.TextField("Interpretation", comp.autoInterpretation);
                if (GUILayout.Button("Remove Component", GUILayout.Width(140))) { p.componentResults.RemoveAt(c); EditorGUILayout.EndVertical(); goto nextPanel; }
                EditorGUILayout.EndVertical();
            }
            if (GUILayout.Button("+ Add Component", GUILayout.Width(140))) p.componentResults.Add(new ComponentResult());
            EditorGUI.indentLevel--;

            p.imagingResult = (Sprite)EditorGUILayout.ObjectField("Image (optional)", p.imagingResult, typeof(Sprite), false);
            p.imageCaption = EditorGUILayout.TextField("Image Caption", p.imageCaption);

            if (GUILayout.Button("Remove Panel", GUILayout.Width(110))) { stage.panelResults.RemoveAt(i); EditorGUILayout.EndVertical(); return; }
            EditorGUILayout.EndVertical();
            nextPanel: ;
        }
        if (GUILayout.Button("+ Add Panel Result")) stage.panelResults.Add(new LabPanelResult { componentResults = new List<ComponentResult>() });
    }

    private void DrawBedsideResults(PatientStage stage)
    {
        for (int i = 0; i < stage.authoredBedsideResults.Count; i++)
        {
            var b = stage.authoredBedsideResults[i];
            EditorGUILayout.BeginVertical(GUI.skin.box);
            b.test = (BedsideTestData)EditorGUILayout.ObjectField("Test", b.test, typeof(BedsideTestData), false);

            if (b.test != null && b.test.IsPanel)
            {
                DrawPanelBedsideFields(b);
            }
            else
            {
                b.patientValue = EditorGUILayout.TextField("Value", b.patientValue);
                b.isAbnormal = EditorGUILayout.Toggle("Abnormal", b.isAbnormal);
                b.clinicalNote = EditorGUILayout.TextField("Clinical Note", b.clinicalNote);
                b.resultImage = (Sprite)EditorGUILayout.ObjectField("Result Image", b.resultImage, typeof(Sprite), false);

                if (b.isAbnormal && b.test != null && b.resultImage == null)
                    EditorGUILayout.HelpBox("Abnormal + no image → nothing will render for the player if the test has hasImageResult set. Assign an image.", MessageType.Warning);
            }

            if (GUILayout.Button("Remove", GUILayout.Width(80))) { stage.authoredBedsideResults.RemoveAt(i); EditorGUILayout.EndVertical(); return; }
            EditorGUILayout.EndVertical();
        }
        if (GUILayout.Button("+ Add Bedside Result")) stage.authoredBedsideResults.Add(new BedsideTestResult());
    }

    // Panel components are picked by object reference (BedsideComponentTemplate), same
    // pattern as DrawPanelResults uses for lab components — no string-matching, no drift risk.
    private void DrawPanelBedsideFields(BedsideTestResult b)
    {
        if (b.componentResults == null) b.componentResults = new List<BedsideComponentResult>();

        var testComponents = b.test.components ?? new List<BedsideComponentTemplate>();
        bool outOfSync = testComponents.Count != b.componentResults.Count ||
                          !testComponents.SequenceEqual(b.componentResults.Select(c => c.componentTemplate));

        if (outOfSync)
        {
            EditorGUILayout.HelpBox(
                $"Authored components don't match this test's definition ({testComponents.Count} expected).",
                MessageType.Warning);
            if (GUILayout.Button("Sync Components From Test Definition"))
            {
                b.componentResults = testComponents.Select(t =>
                {
                    var existing = b.componentResults.Find(c => c.componentTemplate == t);
                    return existing ?? new BedsideComponentResult { componentTemplate = t, patientValue = "", isAbnormal = false };
                }).ToList();
            }
        }

        for (int c = 0; c < b.componentResults.Count; c++)
        {
            var comp = b.componentResults[c];
            EditorGUILayout.BeginVertical("HelpBox");
            EditorGUILayout.LabelField(comp.componentTemplate != null ? comp.componentTemplate.componentName : "(unassigned)", EditorStyles.boldLabel);
            comp.patientValue = EditorGUILayout.TextField("Value", comp.patientValue);
            comp.isAbnormal = EditorGUILayout.Toggle("Abnormal", comp.isAbnormal);
            EditorGUILayout.EndVertical();
        }
    }

    private void DrawImagingResults(PatientStage stage)
    {
        for (int i = 0; i < stage.imagingResults.Count; i++)
        {
            var img = stage.imagingResults[i];
            EditorGUILayout.BeginVertical(GUI.skin.box);
            img.requestTemplate = (ImagingRequestTemplate)EditorGUILayout.ObjectField("Request", img.requestTemplate, typeof(ImagingRequestTemplate), false);
            img.resultImage = (Sprite)EditorGUILayout.ObjectField("Result Image", img.resultImage, typeof(Sprite), false);
            img.radiologyReport = EditorGUILayout.TextField("Radiology Report", img.radiologyReport);
            img.isAbnormal = EditorGUILayout.Toggle("Abnormal", img.isAbnormal);
            if (GUILayout.Button("Remove", GUILayout.Width(80))) { stage.imagingResults.RemoveAt(i); EditorGUILayout.EndVertical(); return; }
            EditorGUILayout.EndVertical();
        }
        if (GUILayout.Button("+ Add Imaging Result")) stage.imagingResults.Add(new ImagingResult());
    }

    // Generic list-of-object-reference editor, used for trueDiagnoses / caseSpecificDifferentials.
    private void DrawObjectRefList<T>(List<T> list, string singularLabel) where T : UnityEngine.Object
    {
        for (int i = 0; i < list.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            list[i] = (T)EditorGUILayout.ObjectField(list[i], typeof(T), false);
            if (GUILayout.Button("✕", GUILayout.Width(22))) { list.RemoveAt(i); EditorGUILayout.EndHorizontal(); return; }
            EditorGUILayout.EndHorizontal();
        }
        if (GUILayout.Button($"+ Add {singularLabel}", GUILayout.Width(160)))
            list.Add(null);
    }

    // ====================================================================
    // CASE CREATE / DUPLICATE
    // ====================================================================

    private void CreateNewCase()
    {
        EnsureFolder(DefaultCaseFolder);

        var existingNames = caseDatabase.allCases
            .Where(c => c.condition != null)
            .Select(c => c.condition.conditionName)
            .ToArray();
        string uniqueName = ObjectNames.GetUniqueName(existingNames, "New Case");

        var condition = ScriptableObject.CreateInstance<PatientCondition>();
        condition.conditionName = uniqueName;
        condition.name = uniqueName + "_Condition";
        AssetDatabase.CreateAsset(condition, AssetDatabase.GenerateUniqueAssetPath($"{DefaultCaseFolder}/{condition.name}.asset"));

        var profile = ScriptableObject.CreateInstance<PatientProfile>();
        profile.patientName = "New Patient";
        profile.name = uniqueName + "_Profile";
        AssetDatabase.CreateAsset(profile, AssetDatabase.GenerateUniqueAssetPath($"{DefaultCaseFolder}/{profile.name}.asset"));

        Undo.RecordObject(caseDatabase, "New Case");
        caseDatabase.allCases.Add(new CaseDefinition
        {
            condition = condition,
            profile = profile,
            compatibleModels = new List<GameObject>()
        });
        EditorUtility.SetDirty(caseDatabase);
        AssetDatabase.SaveAssets();

        selectedCaseIndex = caseDatabase.allCases.Count - 1;
        currentTab = Tab.Cases;
    }

    private void DuplicateCase(int index)
    {
        var src = caseDatabase.allCases[index];
        if (src.condition == null)
        {
            EditorUtility.DisplayDialog("Can't Duplicate", "Selected case has no Condition asset to duplicate.", "OK");
            return;
        }
        EnsureFolder(DefaultCaseFolder);

        var newCondition = Instantiate(src.condition);
        newCondition.conditionName = src.condition.conditionName + " (Copy)";
        newCondition.name = newCondition.conditionName.Replace(" ", "_") + "_Condition";
        AssetDatabase.CreateAsset(newCondition, AssetDatabase.GenerateUniqueAssetPath($"{DefaultCaseFolder}/{newCondition.name}.asset"));

        PatientProfile newProfile = null;
        if (src.profile != null)
        {
            newProfile = Instantiate(src.profile);
            newProfile.name = newCondition.conditionName.Replace(" ", "_") + "_Profile";
            AssetDatabase.CreateAsset(newProfile, AssetDatabase.GenerateUniqueAssetPath($"{DefaultCaseFolder}/{newProfile.name}.asset"));
        }

        Undo.RecordObject(caseDatabase, "Duplicate Case");
        caseDatabase.allCases.Add(new CaseDefinition
        {
            condition = newCondition,
            profile = newProfile,
            compatibleModels = new List<GameObject>(src.compatibleModels)
        });
        EditorUtility.SetDirty(caseDatabase);
        AssetDatabase.SaveAssets();

        selectedCaseIndex = caseDatabase.allCases.Count - 1;
    }

    private static PatientStage CloneStage(PatientStage src)
    {
        return new PatientStage
        {
            template = src.template,
            bedsideNormalRangeKey = src.bedsideNormalRangeKey,
            historyClues = src.historyClues.Select(c => new HistoryClue
            {
                questionTemplate = c.questionTemplate, patientAnswerText = c.patientAnswerText,
                chartNote = c.chartNote, isCriticalRedFlag = c.isCriticalRedFlag
            }).ToList(),
            examinationClues = src.examinationClues.Select(c => new ExaminationClue
            {
                examTemplate = c.examTemplate, positiveFindingText = c.positiveFindingText,
                isCriticalFinding = c.isCriticalFinding, auscultationAudio = c.auscultationAudio, visualEvidence = c.visualEvidence
            }).ToList(),
            labResults = src.labResults.Select(r => new LabResult
            {
                discipline = r.discipline, testTemplate = r.testTemplate, patientValue = r.patientValue,
                isAbnormal = r.isAbnormal, autoInterpretation = r.autoInterpretation,
                imagingResult = r.imagingResult, imageCaption = r.imageCaption
            }).ToList(),
            panelResults = src.panelResults.Select(p => new LabPanelResult
            {
                panelTemplate = p.panelTemplate,
                componentResults = p.componentResults.Select(c => new ComponentResult
                {
                    componentTemplate = c.componentTemplate, patientValue = c.patientValue,
                    isAbnormal = c.isAbnormal, autoInterpretation = c.autoInterpretation
                }).ToList(),
                imagingResult = p.imagingResult, imageCaption = p.imageCaption
            }).ToList(),
            authoredBedsideResults = src.authoredBedsideResults.Select(b => new BedsideTestResult
            {
                test = b.test, patientValue = b.patientValue, isAbnormal = b.isAbnormal,
                clinicalNote = b.clinicalNote, resultImage = b.resultImage,
                componentResults = b.componentResults?.Select(c => new BedsideComponentResult
                {
                    componentTemplate = c.componentTemplate, patientValue = c.patientValue, isAbnormal = c.isAbnormal
                }).ToList() ?? new List<BedsideComponentResult>()
            }).ToList(),
            imagingResults = src.imagingResults.Select(img => new ImagingResult
            {
                requestTemplate = img.requestTemplate, resultImage = img.resultImage,
                radiologyReport = img.radiologyReport, isAbnormal = img.isAbnormal
            }).ToList()
        };
    }

    // ====================================================================
    // PROFILES TAB — standalone profile browsing/editing (not yet linked to a case)
    // ====================================================================

    private void DrawProfilesTab()
    {
        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.BeginVertical(GUILayout.Width(280));
        EditorGUILayout.LabelField("All Patient Profiles", EditorStyles.boldLabel);
        if (GUILayout.Button("+ New Profile"))
        {
            EnsureFolder(DefaultVocabFolder + "/Profiles");
            var p = ScriptableObject.CreateInstance<PatientProfile>();
            p.patientName = "New Patient";
            p.name = "New_Patient_Profile";
            AssetDatabase.CreateAsset(p, AssetDatabase.GenerateUniqueAssetPath($"{DefaultVocabFolder}/Profiles/{p.name}.asset"));
            AssetDatabase.SaveAssets();
            selectedStandaloneProfile = p;
        }

        profileListScroll = EditorGUILayout.BeginScrollView(profileListScroll);
        foreach (var profile in FindAllAssets<PatientProfile>())
        {
            if (GUILayout.Button(profile.patientName + (string.IsNullOrEmpty(profile.patientName) ? profile.name : "")))
                selectedStandaloneProfile = profile;
        }
        EditorGUILayout.EndScrollView();
        EditorGUILayout.EndVertical();

        GUILayout.Space(4);
        EditorGUILayout.BeginVertical(GUI.skin.box);
        if (selectedStandaloneProfile != null)
        {
            profileEditorScroll = EditorGUILayout.BeginScrollView(profileEditorScroll);
            DrawProfileFields(selectedStandaloneProfile);
            EditorGUILayout.EndScrollView();
        }
        else
        {
            EditorGUILayout.HelpBox("Select a profile to edit, or create a new one.", MessageType.None);
        }
        EditorGUILayout.EndVertical();

        EditorGUILayout.EndHorizontal();
    }

    private void DrawProfileFields(PatientProfile profile)
    {
        Undo.RecordObject(profile, "Edit Profile");

        EditorGUILayout.LabelField("Identity", EditorStyles.boldLabel);
        profile.patientName = EditorGUILayout.TextField("Name", profile.patientName);
        profile.age = EditorGUILayout.IntField("Age", profile.age);
        profile.sex = (BiologicalSex)EditorGUILayout.EnumPopup("Sex", profile.sex);

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Presentation", EditorStyles.boldLabel);
        profile.nurseReport = EditorGUILayout.TextField("Nurse Report", profile.nurseReport, GUILayout.Height(40));
        profile.chiefComplaint = EditorGUILayout.TextField("Chief Complaint", profile.chiefComplaint);

        EditorGUILayout.Space(6);
        DrawFoldout("profile_allergies_" + profile.GetInstanceID(), $"Known Allergies ({profile.knownAllergies.Count})",
            () => DrawObjectRefList(profile.knownAllergies, "Allergen"));

        EditorGUILayout.Space(6);
        DrawFoldout("profile_meds_" + profile.GetInstanceID(), $"Current Home Medications ({profile.currentHomeMedications.Count})", () =>
        {
            for (int i = 0; i < profile.currentHomeMedications.Count; i++)
            {
                var med = profile.currentHomeMedications[i];
                EditorGUILayout.BeginVertical(GUI.skin.box);
                med.medication = (InterventionData)EditorGUILayout.ObjectField("Medication", med.medication, typeof(InterventionData), false);
                med.dosageRegimen = EditorGUILayout.TextField("Dosage Regimen", med.dosageRegimen);
                if (GUILayout.Button("Remove", GUILayout.Width(80))) { profile.currentHomeMedications.RemoveAt(i); EditorGUILayout.EndVertical(); return; }
                EditorGUILayout.EndVertical();
            }
            if (GUILayout.Button("+ Add Home Medication")) profile.currentHomeMedications.Add(new HomeMedication());
        });

        EditorGUILayout.Space(6);
        DrawFoldout("profile_pmhx_" + profile.GetInstanceID(), $"Past Medical History ({profile.pastMedicalHistory?.Count ?? 0})", () =>
        {
            if (profile.pastMedicalHistory == null) profile.pastMedicalHistory = new List<string>();
            for (int i = 0; i < profile.pastMedicalHistory.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                profile.pastMedicalHistory[i] = EditorGUILayout.TextField(profile.pastMedicalHistory[i]);
                if (GUILayout.Button("✕", GUILayout.Width(22))) { profile.pastMedicalHistory.RemoveAt(i); EditorGUILayout.EndHorizontal(); return; }
                EditorGUILayout.EndHorizontal();
            }
            if (GUILayout.Button("+ Add Entry", GUILayout.Width(120))) profile.pastMedicalHistory.Add("");
        });

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Social History", EditorStyles.boldLabel);
        profile.isSmoker = EditorGUILayout.Toggle("Smoker", profile.isSmoker);
        profile.alcoholUnitsPerWeek = EditorGUILayout.FloatField("Alcohol Units / Week", profile.alcoholUnitsPerWeek);
        profile.usesRecreationalDrugs = EditorGUILayout.Toggle("Recreational Drug Use", profile.usesRecreationalDrugs);

        EditorUtility.SetDirty(profile);
    }

    // ====================================================================
    // VOCABULARY TAB — browse/create every Tier-1 reusable asset type
    // ====================================================================

    private void DrawVocabularyTab()
    {
        vocabScroll = EditorGUILayout.BeginScrollView(vocabScroll);
        EditorGUILayout.HelpBox(
            "Every reusable 'vocabulary' asset type in one place. Create new entries here, " +
            "then reference them by dragging into the Cases tab. Editing a template's own fields " +
            "still happens in Unity's normal Inspector — use Ping to jump to it.", MessageType.None);

        foreach (var (label, type, folder) in VocabTypes)
        {
            var assets = FindAllAssets(type);
            DrawFoldout("vocab_" + type.Name, $"{label} ({assets.Count})", () =>
            {
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button($"+ New {label.TrimEnd('s')}", GUILayout.Width(180)))
                {
                    EnsureFolder(folder);
                    var asset = ScriptableObject.CreateInstance(type);
                    string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/New{type.Name}.asset");
                    AssetDatabase.CreateAsset(asset, path);
                    AssetDatabase.SaveAssets();
                    Selection.activeObject = asset;
                    EditorGUIUtility.PingObject(asset);
                }
                EditorGUILayout.EndHorizontal();

                foreach (var asset in assets)
                {
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.ObjectField(asset, type, false);
                    if (GUILayout.Button("Edit", GUILayout.Width(45)))
                    {
                        Selection.activeObject = asset;
                        EditorGUIUtility.PingObject(asset);
                    }
                    EditorGUILayout.EndHorizontal();
                }
            });
        }

        EditorGUILayout.EndScrollView();
    }

    // ====================================================================
    // VALIDATE TAB
    // ====================================================================

    private void DrawValidateTab()
    {
        if (GUILayout.Button("Run Validation", GUILayout.Height(28)))
            RunValidation();

        validateScroll = EditorGUILayout.BeginScrollView(validateScroll);

        if (validationIssues.Count == 0)
            EditorGUILayout.HelpBox("No issues found (or validation hasn't been run yet). Click Run Validation above.", MessageType.Info);

        for (int i = 0; i < validationIssues.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.HelpBox(validationIssues[i], MessageType.Warning);
            if (validationTargets[i] != null && GUILayout.Button("Ping", GUILayout.Width(50), GUILayout.Height(38)))
                EditorGUIUtility.PingObject(validationTargets[i]);
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();
    }

    private void RunValidation()
    {
        validationIssues.Clear();
        validationTargets.Clear();

        var seenNames = new HashSet<string>();

        foreach (var def in caseDatabase.allCases)
        {
            var c = def.condition;
            string label = c != null ? c.conditionName : "(unnamed case)";

            if (c == null) { Add($"[{label}] Case has no Condition asset assigned.", def.profile); continue; }
            if (def.profile == null) Add($"[{label}] Case has no Profile assigned.", c);

            if (!string.IsNullOrEmpty(c.conditionName))
            {
                if (!seenNames.Add(c.conditionName))
                    Add($"[{label}] Duplicate condition name — will confuse spawn logs and save files.", c);
            }

            if (c.stages == null || c.stages.Count == 0)
            {
                Add($"[{label}] Has zero stages authored.", c);
            }
            else
            {
                if (c.startingStageIndex < 0 || c.startingStageIndex >= c.stages.Count)
                    Add($"[{label}] startingStageIndex ({c.startingStageIndex}) is out of range for {c.stages.Count} stage(s).", c);

                for (int i = 0; i < c.stages.Count; i++)
                    if (c.stages[i].template == null)
                        Add($"[{label}] Stage [{i}] has no DiseaseStageTemplate assigned.", c);
            }

            var missingTrueDiag = c.trueDiagnoses.Where(d => d != null && !c.caseSpecificDifferentials.Contains(d)).ToList();
            if (missingTrueDiag.Count > 0)
                Add($"[{label}] {missingTrueDiag.Count} true diagnosis(es) not present in the visible differential pool — unwinnable as authored.", c);

            if (c.trueDiagnoses == null || c.trueDiagnoses.Count == 0)
                Add($"[{label}] No true diagnoses set — case has no correct answer.", c);

            if (def.compatibleModels == null || def.compatibleModels.Count == 0)
            {
                Add($"[{label}] No compatible character models assigned — PatientSpawner cannot spawn this case.", c);
            }
            else
            {
                foreach (var model in def.compatibleModels)
                {
                    if (model == null) Add($"[{label}] compatibleModels contains an empty slot.", c);
                    else if (model.GetComponent<PatientController>() == null)
                        Add($"[{label}] Model '{model.name}' has no PatientController component.", c);
                }
            }

            foreach (var stage in c.stages ?? new List<PatientStage>())
            {
                foreach (var b in stage.authoredBedsideResults)
                    if (b.isAbnormal && b.test != null && b.resultImage == null)
                        Add($"[{label}] Abnormal bedside result for '{b.test.name}' has no image — nothing will render if the test expects one.", c);
            }
        }

        void Add(string msg, UnityEngine.Object target)
        {
            validationIssues.Add(msg);
            validationTargets.Add(target);
        }
    }

    // ====================================================================
    // SHARED UTILITIES
    // ====================================================================

    private void DrawFoldout(string key, string title, Action drawContent)
    {
        bool open = foldouts.TryGetValue(key, out var v) && v;
        foldouts[key] = EditorGUILayout.Foldout(open, title, true, EditorStyles.foldoutHeader);
        if (foldouts[key])
        {
            EditorGUI.indentLevel++;
            drawContent();
            EditorGUI.indentLevel--;
            EditorGUILayout.Space(2);
        }
    }

    private static List<T> FindAllAssets<T>() where T : UnityEngine.Object
    {
        return FindAllAssets(typeof(T)).Cast<T>().ToList();
    }

    private static List<UnityEngine.Object> FindAllAssets(Type type)
    {
        var result = new List<UnityEngine.Object>();
        string[] guids = AssetDatabase.FindAssets($"t:{type.Name}");
        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath(path, type);
            if (asset != null) result.Add(asset);
        }
        return result;
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = $"{current}/{parts[i]}";
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
#endif