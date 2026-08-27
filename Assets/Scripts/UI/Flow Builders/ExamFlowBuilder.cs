using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class ExamFlowBuilder
{
    public static ListScreenRequest BuildSystemRequest(PatientController patient, PlayerInventory inventory, UINavigator nav, ExaminationDatabase db, IGameServices services)
    {
        var options = new List<ListOption>();
        foreach (MedicalSystem system in Enum.GetValues(typeof(MedicalSystem)))
        {
            if (GetExamTypesForSystem(system).Count == 0) continue;
            MedicalSystem captured = system;
            options.Add(new ListOption
            {
                Label = FormatEnumName(captured.ToString()),
                OnSelected = () => nav.Push(ScreenIds.ExamTypeSelect, BuildTypeRequest(patient, inventory, nav, db, captured, services))
            });
        }
        return new ListScreenRequest { Title = "Select System to Examine", Options = options };
    }

    private static List<ExamType> GetExamTypesForSystem(MedicalSystem system)
    {
        switch (system)
        {
            case MedicalSystem.Cardiovascular:
                return new List<ExamType> { ExamType.Inspection, ExamType.Palpation, ExamType.Percussion, ExamType.Auscultation };
            case MedicalSystem.Respiratory:
                return new List<ExamType> { ExamType.Inspection, ExamType.Palpation, ExamType.Percussion, ExamType.Auscultation, ExamType.SpecialTests };
            case MedicalSystem.Gastrointestinal:
                return new List<ExamType> { ExamType.Inspection, ExamType.Palpation, ExamType.Percussion, ExamType.Auscultation, ExamType.SpecialTests };
            case MedicalSystem.Neurological:
                return new List<ExamType> { ExamType.CranialNerves, ExamType.MotorExamination, ExamType.SensoryExamination, ExamType.Reflexes, ExamType.Coordination, ExamType.Gait, ExamType.SpecialTests };
            case MedicalSystem.Musculoskeletal:
                return new List<ExamType> { ExamType.InspectionMSK, ExamType.PalpationMSK, ExamType.RangeOfMotion, ExamType.SpecialTests };
            case MedicalSystem.GeneralConstitutional:
                return new List<ExamType> {
                    ExamType.GeneralInspection, ExamType.SkinExam,
                    ExamType.MSEAppearance, ExamType.MSEBehavior, ExamType.MSESpeech,
                    ExamType.MSEMood, ExamType.MSEAffect, ExamType.MSECognition, ExamType.MSEInsightJudgment
                };
            default:
                return new List<ExamType>();
        }
    }

    public static ListScreenRequest BuildTypeRequest(PatientController patient, PlayerInventory inventory, UINavigator nav, ExaminationDatabase db, MedicalSystem system, IGameServices services)
    {
        if (system == MedicalSystem.GeneralConstitutional)
        {
            var options = new List<ListOption>
            {
                new ListOption { Label = "General Inspection", OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect, BuildSiteRequest(patient, inventory, db, system, ExamType.GeneralInspection, services)) },
                new ListOption { Label = "Skin Exam", OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect, BuildSiteRequest(patient, inventory, db, system, ExamType.SkinExam, services)) },
                new ListOption { Label = "Mental Status Exam (MSE)", OnSelected = () => nav.Push(ScreenIds.ExamTypeSelect, BuildMSEGroupRequest(patient, inventory, nav, db, system, services)) }
            };
            return new ListScreenRequest { Title = $"{FormatEnumName(system.ToString())} ??? Select Exam", Options = options };
        }

        var relevantTypes = GetExamTypesForSystem(system);
        var defaultOptions = new List<ListOption>();
        foreach (ExamType type in relevantTypes)
        {
            ExamType captured = type;
            defaultOptions.Add(new ListOption
            {
                Label = FormatEnumName(captured.ToString()),
                OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect, BuildSiteRequest(patient, inventory, db, system, captured, services))
            });
        }
        if (defaultOptions.Count == 0)
            defaultOptions.Add(new ListOption { Label = "No exam types available for this system.", Interactable = false });
        return new ListScreenRequest { Title = $"{FormatEnumName(system.ToString())} ??? Select Exam Type", Options = defaultOptions };
    }

    private static ListScreenRequest BuildMSEGroupRequest(PatientController patient, PlayerInventory inventory, UINavigator nav, ExaminationDatabase db, MedicalSystem system, IGameServices services)
    {
        var mseTypes = new List<ExamType> { ExamType.MSEAppearance, ExamType.MSEBehavior, ExamType.MSESpeech, ExamType.MSEMood, ExamType.MSEAffect, ExamType.MSECognition, ExamType.MSEInsightJudgment };
        var options = new List<ListOption>();
        foreach (ExamType type in mseTypes)
        {
            ExamType captured = type;
            options.Add(new ListOption
            {
                Label = FormatEnumName(captured.ToString()),
                OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect, BuildSiteRequest(patient, inventory, db, system, captured, services))
            });
        }
        return new ListScreenRequest { Title = "Mental Status Exam (MSE)", Options = options };
    }

    public static AnswerableListRequest BuildSiteRequest(PatientController patient, PlayerInventory inventory, ExaminationDatabase db, MedicalSystem system, ExamType type, IGameServices services)
    {
        var sites = db.GetSitesBySystemAndType(system, type);
        var options = new List<AnswerableOption>();
        foreach (var site in sites)
        {
            if (site == null) continue;
            options.Add(BuildSiteOption(patient, inventory, site, services));
        }
        return new AnswerableListRequest { Title = $"{FormatEnumName(system.ToString())} ??? {FormatEnumName(type.ToString())}", Options = options };
    }

    private static AnswerableOption BuildSiteOption(PatientController patient, PlayerInventory inventory, ExaminationTemplate site, IGameServices services)
    {
        var tabletExam = services.TabletExam;
        bool alreadyPerformed = tabletExam.WasPerformed(patient, site);
        TabletExamEntry saved = tabletExam.GetEntryFor(patient, site);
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
                if (!alreadyPerformed) tabletExam.MarkPerformed(patient, site);
                return new AnswerResult { ChartNote = finding, SpokenAnswer = finding, IsPositive = clue != null };
            },
            SavePositiveOrNegative = (result, isPositive) =>
                tabletExam.SetEntry(patient, site, saved, site.specificBodyPart, result.ChartNote, isPositive),
            BuildFollowUps = null
        };
    }

    private static string FormatEnumName(string raw) => Regex.Replace(raw, "([a-z])([A-Z])", "$1 $2");
}
