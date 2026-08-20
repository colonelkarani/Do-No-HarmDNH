using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class ExamFlowBuilder
{

public static ListScreenRequest BuildSystemRequest(PatientController patient, PlayerInventory inventory, UINavigator nav, ExaminationDatabase db)
{
    var options = new List<ListOption>();
    foreach (MedicalSystem system in Enum.GetValues(typeof(MedicalSystem)))
    {
        if (GetExamTypesForSystem(system).Count == 0) continue;
        MedicalSystem captured = system;
        options.Add(new ListOption
        {
            Label = FormatEnumName(captured.ToString()),
            OnSelected = () => nav.Push(ScreenIds.ExamTypeSelect,
                BuildTypeRequest(patient, inventory, nav, db, captured))
        });
    }
    return new ListScreenRequest { Title = "Select System to Examine", Options = options };
}

// 2. REPLACE GetExamTypesForSystem with this medically accurate mapping
private static List<ExamType> GetExamTypesForSystem(MedicalSystem system)
{
    switch (system)
    {
        // ---------- Traditional Bedside Systems (Hutchison's core) ----------
        case MedicalSystem.Cardiovascular:
            return new List<ExamType> { ExamType.Inspection, ExamType.Palpation, ExamType.Percussion, ExamType.Auscultation};

        case MedicalSystem.Respiratory:
            return new List<ExamType> { ExamType.Inspection, ExamType.Palpation, ExamType.Percussion, ExamType.Auscultation, ExamType.SpecialTests };

        case MedicalSystem.Gastrointestinal:
            return new List<ExamType> { ExamType.Inspection, ExamType.Palpation, ExamType.Percussion, ExamType.Auscultation, ExamType.SpecialTests };

        case MedicalSystem.Neurological:
            return new List<ExamType> { ExamType.CranialNerves, ExamType.MotorExamination, ExamType.SensoryExamination, ExamType.Reflexes, ExamType.Coordination, ExamType.Gait , ExamType.SpecialTests};

        case MedicalSystem.Musculoskeletal:
            return new List<ExamType> { ExamType.InspectionMSK, ExamType.PalpationMSK, ExamType.RangeOfMotion, ExamType.SpecialTests };

        // ---------- The "General / Constitutional" Bucket (Hutchison's first chapter) ----------
        // This covers: General appearance, hands, nails, face, skin, vital signs, AND Mental Status.
        case MedicalSystem.GeneralConstitutional:
            return new List<ExamType> {
                ExamType.GeneralInspection, // Hands, face, gait from the door
                ExamType.SkinExam,          // Rashes, pallor, cyanosis, jaundice
                // Mental Status Exam (MSE) - fits here perfectly in General Survey
                ExamType.MSEAppearance,
                ExamType.MSEBehavior,
                ExamType.MSESpeech,
                ExamType.MSEMood,
                ExamType.MSEAffect,
                ExamType.MSECognition,
                ExamType.MSEInsightJudgment
            };

        // ---------- Systems with NO Bedside Physical Exam (Labs/History only) ----------
        // These are HIDDEN from the "Examination Chart" button.
        case MedicalSystem.HematologyOncology:
        case MedicalSystem.Endocrine:
        case MedicalSystem.RenalUrological:
        // If you add Ophthalmology/ENT later, they would go here as their own mapped lists.
        default:
            return new List<ExamType>(); // Empty list = invisible to the player
    }
}

public static ListScreenRequest BuildTypeRequest(
    PatientController patient, PlayerInventory inventory, UINavigator nav, ExaminationDatabase db, MedicalSystem system)
{
    if (system == MedicalSystem.GeneralConstitutional)
    {
        var options = new List<ListOption>
        {
            new ListOption
            {
                Label = "General Inspection",
                OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect,
                    BuildSiteRequest(patient, inventory, db, system, ExamType.GeneralInspection))
            },
            new ListOption
            {
                Label = "Skin Exam",
                OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect,
                    BuildSiteRequest(patient, inventory, db, system, ExamType.SkinExam))
            },
            new ListOption
            {
                Label = "Mental Status Exam (MSE)",
                OnSelected = () => nav.Push(ScreenIds.ExamTypeSelect,
                    BuildMSEGroupRequest(patient, inventory, nav, db, system))
            }
        };
        return new ListScreenRequest { Title = $"{FormatEnumName(system.ToString())} — Select Exam", Options = options };
    }

    var relevantTypes = GetExamTypesForSystem(system);
    var defaultOptions = new List<ListOption>();
    foreach (ExamType type in relevantTypes)
    {
        ExamType captured = type;
        defaultOptions.Add(new ListOption
        {
            Label = FormatEnumName(captured.ToString()),
            OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect,
                BuildSiteRequest(patient, inventory, db, system, captured))
        });
    }
    if (defaultOptions.Count == 0)
        defaultOptions.Add(new ListOption { Label = "No exam types available for this system.", Interactable = false });

    return new ListScreenRequest { Title = $"{FormatEnumName(system.ToString())} — Select Exam Type", Options = defaultOptions };
}

 
private static ListScreenRequest BuildMSEGroupRequest(
    PatientController patient, PlayerInventory inventory, UINavigator nav, ExaminationDatabase db, MedicalSystem system)
{
    var mseTypes = new List<ExamType>
    {
        ExamType.MSEAppearance, ExamType.MSEBehavior, ExamType.MSESpeech,
        ExamType.MSEMood, ExamType.MSEAffect, ExamType.MSECognition, ExamType.MSEInsightJudgment
    };
    var options = new List<ListOption>();
    foreach (ExamType type in mseTypes)
    {
        ExamType captured = type;
        options.Add(new ListOption
        {
            Label = FormatEnumName(captured.ToString()),
            OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect,
                BuildSiteRequest(patient, inventory, db, system, captured))
        });
    }
    return new ListScreenRequest { Title = "Mental Status Exam (MSE)", Options = options };
}

    public static AnswerableListRequest BuildSiteRequest(
        PatientController patient, PlayerInventory inventory, ExaminationDatabase db, MedicalSystem system, ExamType type)
    {
        var sites = db.GetSitesBySystemAndType(system, type);
        var options = new List<AnswerableOption>();
        foreach (var site in sites)
        {
            if (site == null) continue;
            options.Add(BuildSiteOption(patient, inventory, site));
        }
        return new AnswerableListRequest { Title = $"{FormatEnumName(system.ToString())} — {FormatEnumName(type.ToString())}", Options = options };
    }

 private static AnswerableOption BuildSiteOption(PatientController patient, PlayerInventory inventory, ExaminationTemplate site)
{
    bool alreadyPerformed = PlayerTabletExam.Instance != null && PlayerTabletExam.Instance.WasPerformed(patient, site);
    TabletExamEntry saved = PlayerTabletExam.Instance?.GetEntryFor(patient, site);

    // The actual fix: check requiredTool against the player's held items.
    bool hasTool = site.requiredTool == null || inventory.items.Exists(s => s.data == site.requiredTool);
    string label = hasTool ? site.specificBodyPart : $"{site.specificBodyPart} (need {site.requiredTool.itemName})";

    return new AnswerableOption
    {
        Label = label,
        IndentLevel = 0,
        Interactable = hasTool,
        AlreadyAnswered = alreadyPerformed,
        HasSavedEntry = saved != null,
        SavedWasPositive = saved?.isPositive ?? false,
        Resolve = () =>
        {
            string finding = site.defaultNegativeFinding;
            var clue = patient.CurrentStage?.examinationClues.Find(c => c.examTemplate == site);
            if (clue != null) finding = clue.positiveFindingText;
            if (!alreadyPerformed)
                PlayerTabletExam.Instance?.MarkPerformed(patient, site);
            return new AnswerResult { ChartNote = finding, SpokenAnswer = finding, IsPositive = clue != null };
        },
        SavePositiveOrNegative = (result, isPositive) =>
            PlayerTabletExam.Instance?.SetEntry(patient, site, saved, site.specificBodyPart, result.ChartNote, isPositive),
        BuildFollowUps = null
    };
}
    private static string FormatEnumName(string raw) => Regex.Replace(raw, "([a-z])([A-Z])", "$1 $2");
}