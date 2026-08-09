using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Text;

public class TabletViewer : MonoBehaviour
{
    [SerializeField] private InputActionReference viewLogAction; // bind to Tab
    [SerializeField] private GameObject tabletPanel;
    [SerializeField] private TextMeshProUGUI tabletText;

    private PatientController currentTarget;
    private bool isOpen = false;

    private void Awake()
    {
        if (tabletPanel != null) tabletPanel.SetActive(false);
    }

    private void OnEnable()  { if (viewLogAction != null) viewLogAction.action.Enable(); }
    private void OnDisable() { if (viewLogAction != null) viewLogAction.action.Disable(); }

    private void Update()
    {
        if (viewLogAction != null && viewLogAction.action.WasPressedThisFrame())
            Toggle();
    }

    public void SetTarget(PatientController patient)
    {
        currentTarget = patient;
        if (isOpen) Refresh();
    }

    private void Toggle()
    {
        isOpen = !isOpen;
        if (tabletPanel != null) tabletPanel.SetActive(isOpen);
        if (isOpen) Refresh();
    }

    private void Refresh()
    {
        if (tabletText == null) return;

        if (currentTarget == null)
        {
            tabletText.text = "No patient selected.";
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"=== {currentTarget.name} ===\n");

        var histRecord = PlayerTabletHistory.Instance?.GetOrCreateRecord(currentTarget);
        if (histRecord != null)
        {
            sb.AppendLine("<b>History — Important Positives</b>");
            foreach (var e in histRecord.importantPositives)
                sb.AppendLine($"{e.answerText}");
               // sb.AppendLine($"  {e.questionText}: {e.answerText}");

            sb.AppendLine("\n<b>History — Negatives</b>");
            foreach (var e in histRecord.generalFindings)
                //sb.AppendLine($"  {e.questionText}: {e.answerText}");
                sb.AppendLine($"{e.answerText}");
        }

        var examRecord = PlayerTabletExam.Instance?.GetOrCreateRecord(currentTarget);
        if (examRecord != null)
        {
            sb.AppendLine("\n<b>Examination — Important Positives</b>");
            foreach (var e in examRecord.importantPositives)
                sb.AppendLine($"  {e.bodyPart}: {e.findingText}");

            sb.AppendLine("\n<b>Examination — Negatives</b>");
            foreach (var e in examRecord.generalFindings)
                sb.AppendLine($"  {e.bodyPart}: {e.findingText}");
        }

        tabletText.text = sb.ToString();
    }
}