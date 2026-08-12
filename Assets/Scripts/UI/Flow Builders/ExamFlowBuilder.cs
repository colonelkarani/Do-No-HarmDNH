using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class ExamFlowBuilder
{
    public static ListScreenRequest BuildSystemRequest(PatientController patient, UINavigator nav, ExaminationDatabase db)
    {
        var options = new List<ListOption>();
        foreach (MedicalSystem system in Enum.GetValues(typeof(MedicalSystem)))
        {
            MedicalSystem captured = system;
            options.Add(new ListOption
            {
                Label = FormatEnumName(captured.ToString()),
                OnSelected = () => nav.Push(ScreenIds.ExamTypeSelect, BuildTypeRequest(patient, nav, db, captured))
            });
        }
        return new ListScreenRequest { Title = "Select System to Examine", Options = options };
    }

    public static ListScreenRequest BuildTypeRequest(PatientController patient, UINavigator nav, ExaminationDatabase db, MedicalSystem system)
    {
        var options = new List<ListOption>();
        foreach (ExamType type in Enum.GetValues(typeof(ExamType)))
        {
            ExamType captured = type;
            options.Add(new ListOption
            {
                Label = FormatEnumName(captured.ToString()),
                OnSelected = () => nav.Push(ScreenIds.ExamSiteSelect, BuildSiteRequest(patient, db, system, captured))
            });
        }
        return new ListScreenRequest { Title = $"{FormatEnumName(system.ToString())} — Select Exam Type", Options = options };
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