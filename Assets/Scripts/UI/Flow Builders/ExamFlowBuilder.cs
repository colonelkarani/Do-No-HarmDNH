using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class ExamFlowBuilder
{
// 1. REPLACE BuildSystemRequest with this filtered version
public static ListScreenRequest BuildSystemRequest(PatientController patient, UINavigator nav, ExaminationDatabase db)
{
    var options = new List<ListOption>();

    foreach (MedicalSystem system in Enum.GetValues(typeof(MedicalSystem)))
    {
        // HIDE systems that have NO physical exam types defined for them
        if (GetExamTypesForSystem(system).Count == 0)
            continue;

        MedicalSystem captured = system;
        options.Add(new ListOption
        {
            Label = FormatEnumName(captured.ToString()),
            OnSelected = () => nav.Push(ScreenIds.ExamTypeSelect,
                BuildTypeRequest(patient, nav, db, captured))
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
// 1. REPLACE BuildTypeRequest with this:
    public static ListScreenRequest BuildTypeRequest(
        PatientController patient, 
        UINavigator nav, 
        ExaminationDatabase db, 
        MedicalSystem system)
    {
        // ---------- SPECIAL CASE: General Constitutional gets a grouped view ----------
        if (system == MedicalSystem.GeneralConstitutional)
        {
            var options = new List<ListOption>
            {
                new ListOption
                {
                    Label = "General Inspection",
                    OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect,
                        BuildSiteRequest(patient, db, system, ExamType.GeneralInspection))
                },
                new ListOption
                {
                    Label = "Skin Exam",
                    OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect,
                        BuildSiteRequest(patient, db, system, ExamType.SkinExam))
                },
                new ListOption
                {
                    Label = "Mental Status Exam (MSE)",
                    OnSelected = () => nav.Push(ScreenIds.ExamTypeSelect, // Reuse the same screen ID for the nested list
                        BuildMSEGroupRequest(patient, nav, db, system))
                }
            };

            return new ListScreenRequest 
            { 
                Title = $"{FormatEnumName(system.ToString())} — Select Exam", 
                Options = options 
            };
        }

        // ---------- DEFAULT: All other systems (Cardio, Resp, Neuro, MSK) ----------
        var relevantTypes = GetExamTypesForSystem(system);
        var defaultOptions = new List<ListOption>();

        foreach (ExamType type in relevantTypes)
        {
            ExamType captured = type;
            defaultOptions.Add(new ListOption
            {
                Label = FormatEnumName(captured.ToString()),
                OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect,
                    BuildSiteRequest(patient, db, system, captured))
            });
        }

        if (defaultOptions.Count == 0)
            defaultOptions.Add(new ListOption 
            { 
                Label = "No exam types available for this system.", 
                Interactable = false 
            });

        return new ListScreenRequest 
        { 
            Title = $"{FormatEnumName(system.ToString())} — Select Exam Type", 
            Options = defaultOptions 
        };
    }

     private static ListScreenRequest BuildMSEGroupRequest(
        PatientController patient, 
        UINavigator nav, 
        ExaminationDatabase db, 
        MedicalSystem system)
    {
        // Explicitly list only the MSE sub-types
        var mseTypes = new List<ExamType> 
        {
            ExamType.MSEAppearance,
            ExamType.MSEBehavior,
            ExamType.MSESpeech,
            ExamType.MSEMood,
            ExamType.MSEAffect,
            ExamType.MSECognition,
            ExamType.MSEInsightJudgment
        };

        var options = new List<ListOption>();

        foreach (ExamType type in mseTypes)
        {
            ExamType captured = type;
            options.Add(new ListOption
            {
                Label = FormatEnumName(captured.ToString()),
                OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect,
                    BuildSiteRequest(patient, db, system, captured))
            });
        }

        return new ListScreenRequest 
        { 
            Title = "Mental Status Exam (MSE)", 
            Options = options 
        };
    }

    public static AnswerableListRequest BuildSiteRequest(PatientController patient, ExaminationDatabase db, MedicalSystem system, ExamType type)
    {
        var sites = db.GetSitesBySystemAndType(system, type);
        var options = new List<AnswerableOption>();
        foreach (var site in sites)
        {
            if (site == null) continue;
            options.Add(BuildSiteOption(patient, site));
        }
        return new AnswerableListRequest { Title = $"{FormatEnumName(system.ToString())} — {FormatEnumName(type.ToString())}", Options = options };
    }

    private static AnswerableOption BuildSiteOption(PatientController patient, ExaminationTemplate site)
    {
        bool alreadyPerformed = PlayerTabletExam.Instance != null && PlayerTabletExam.Instance.WasPerformed(patient, site);
        TabletExamEntry saved = PlayerTabletExam.Instance?.GetEntryFor(patient, site);

        return new AnswerableOption
        {
            Label = site.specificBodyPart,
            IndentLevel = 0,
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

            BuildFollowUps = null // exam sites have no nested follow-ups
        };
    }

    private static string FormatEnumName(string raw) => Regex.Replace(raw, "([a-z])([A-Z])", "$1 $2");
}