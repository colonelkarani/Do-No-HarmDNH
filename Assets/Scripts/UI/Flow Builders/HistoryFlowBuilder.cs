using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class HistoryFlowBuilder
{
    public static ListScreenRequest BuildCategoryRequest(PatientController patient, UINavigator nav, HistoryQuestionDatabase db, IGameServices services)
    {
        var options = new List<ListOption>();
        foreach (HistoryCategory category in Enum.GetValues(typeof(HistoryCategory)))
        {
            if (category == HistoryCategory.ObstetricGynecological &&
                patient.profile != null && patient.profile.sex == BiologicalSex.Male)
                continue;
            HistoryCategory captured = category;
            options.Add(new ListOption
            {
                Label = FormatEnumName(captured.ToString()),
                OnSelected = () =>
                {
                    if (captured == HistoryCategory.SystemicReview)
                        nav.Push(ScreenIds.HistorySystemSelect, BuildSystemRequest(patient, nav, db, services));
                    else
                        nav.Push(ScreenIds.HistoryQuestionSelect,
                            BuildQuestionRequest(patient, db, FormatEnumName(captured.ToString()), db.GetQuestionsByCategory(captured), services));
                }
            });
        }
        return new ListScreenRequest { Title = "History ??? Select Section", Options = options };
    }

    public static ListScreenRequest BuildSystemRequest(PatientController patient, UINavigator nav, HistoryQuestionDatabase db, IGameServices services)
    {
        var options = new List<ListOption>();
        foreach (MedicalSystem system in Enum.GetValues(typeof(MedicalSystem)))
        {
            MedicalSystem captured = system;
            options.Add(new ListOption
            {
                Label = FormatEnumName(captured.ToString()),
                OnSelected = () => nav.Push(ScreenIds.HistoryQuestionSelect,
                    BuildQuestionRequest(patient, db, $"Review of Systems ??? {FormatEnumName(captured.ToString())}", db.GetQuestionsBySystem(captured), services))
            });
        }
        return new ListScreenRequest { Title = "Review of Systems ??? Select System", Options = options };
    }

    public static AnswerableListRequest BuildQuestionRequest(PatientController patient, HistoryQuestionDatabase db, string title, List<HistoryQuestionTemplate> questions, IGameServices services)
    {
        var options = new List<AnswerableOption>();
        foreach (var q in questions)
        {
            if (q == null || q.parentQuestionRequirement != null) continue;
            options.Add(BuildQuestionOption(patient, db, q, 0, services));
        }
        return new AnswerableListRequest { Title = title, Options = options };
    }

    private static AnswerableOption BuildQuestionOption(PatientController patient, HistoryQuestionDatabase db, HistoryQuestionTemplate question, int indent, IGameServices services)
    {
        var tabletHistory = services.TabletHistory;
        bool alreadyAsked = tabletHistory.WasAsked(patient, question);
        TabletHistoryEntry saved = tabletHistory.GetEntryFor(patient, question);

        return new AnswerableOption
        {
            Label = question.questionText,
            IndentLevel = indent,
            AlreadyAnswered = alreadyAsked,
            HasSavedEntry = saved != null,
            SavedWasPositive = saved?.isPositive ?? false,
            Resolve = () =>
            {
                string spoken = question.defaultNegativeAnswer;
                string chart = !string.IsNullOrEmpty(question.defaultNegativeChartNote) ? question.defaultNegativeChartNote : spoken;
                bool positive = false;
                var clue = patient.CurrentStage?.historyClues.Find(c => c.questionTemplate == question);
                if (clue != null)
                {
                    spoken = clue.patientAnswerText;
                    chart = !string.IsNullOrEmpty(clue.chartNote) ? clue.chartNote : spoken;
                    positive = true;
                }
                if (!alreadyAsked) tabletHistory.MarkAsked(patient, question);
                return new AnswerResult { ChartNote = chart, SpokenAnswer = spoken, IsPositive = positive };
            },
            SavePositiveOrNegative = (result, isPositive) =>
                tabletHistory.SetEntry(patient, question, saved, question.questionText, result.ChartNote, isPositive),
            BuildFollowUps = (result) =>
            {
                var followUpTemplates = db.allQuestions.FindAll(q =>
                    q != null && q.parentQuestionRequirement == question &&
                    (!q.requiresPositiveParentAnswer || result.IsPositive));
                var followUpOptions = new List<AnswerableOption>();
                foreach (var fu in followUpTemplates)
                    followUpOptions.Add(BuildQuestionOption(patient, db, fu, indent + 1, services));
                return followUpOptions;
            }
        };
    }

    private static string FormatEnumName(string raw) => Regex.Replace(raw, "([a-z])([A-Z])", "$1 $2");
}
