using UnityEngine;
using System.Collections;

public interface IInterventionProcessor
{
    void Perform(PatientController patient, InterventionData intervention, PlayerInventory inventory, DrugInteractionRuleDatabase interactionDb);
}

public class InterventionProcessor : MonoBehaviour, IInterventionProcessor, IServiceConsumer
{
    private IGameServices _services;
    public void Inject(IGameServices services) => _services = services;

    public void Perform(PatientController patient, InterventionData intervention, PlayerInventory inventory, DrugInteractionRuleDatabase interactionDb)
    {
        if (intervention.performDuration <= 0f)
        {
            _services.InterventionAdministrator.TryAdminister(patient, intervention, inventory, interactionDb);
            return;
        }
        StartCoroutine(TimedRoutine(patient, intervention, inventory, interactionDb));
    }

    private IEnumerator TimedRoutine(PatientController patient, InterventionData intervention, PlayerInventory inventory, DrugInteractionRuleDatabase interactionDb)
    {
        _services.Processing.Show($"Performing {intervention.interventionName}...");
        yield return new WaitForSeconds(intervention.performDuration);
        _services.Processing.Hide();
        _services.InterventionAdministrator.TryAdminister(patient, intervention, inventory, interactionDb);
    }
}
