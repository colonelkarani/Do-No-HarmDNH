using UnityEngine;
using System.Collections;

public class InterventionProcessor : MonoBehaviour
{
    public static InterventionProcessor Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public void Perform(PatientController patient, InterventionData intervention,
        PlayerInventory inventory, DrugInteractionRuleDatabase interactionDb)
    {
        if (intervention.performDuration <= 0f)
        {
            InterventionAdministrator.TryAdminister(patient, intervention, inventory, interactionDb);
            return;
        }
        StartCoroutine(TimedRoutine(patient, intervention, inventory, interactionDb));
    }

    private IEnumerator TimedRoutine(PatientController patient, InterventionData intervention,
        PlayerInventory inventory, DrugInteractionRuleDatabase interactionDb)
    {
        ProcessingIndicatorUI.Instance?.Show($"Performing {intervention.interventionName}...");
        yield return new WaitForSeconds(intervention.performDuration);
        ProcessingIndicatorUI.Instance?.Hide();
        InterventionAdministrator.TryAdminister(patient, intervention, inventory, interactionDb);
    }
}