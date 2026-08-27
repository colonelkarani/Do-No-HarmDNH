using UnityEngine;

// The ONLY MonoBehaviour allowed to know how the service graph is built.
// DefaultExecutionOrder(-10000) guarantees this Awake() runs before every
// other script's Awake() in the scene, so consumers can safely read their
// injected services even from their own Awake().
[DefaultExecutionOrder(-10000)]
public class GameBootstrapper : MonoBehaviour
{
    [Header("Scene-owned presenter/processor components")]
    [SerializeField] private WarningUI warningUI;
    [SerializeField] private ProcessingIndicatorUI processingIndicator;
    [SerializeField] private GameplayInputLock gameplayInputLock;
    [SerializeField] private PatientExaminationView examinationView;
    [SerializeField] private ImagingProcessor imagingProcessor;
    [SerializeField] private InterventionProcessor interventionProcessor;

    public IGameServices Services { get; private set; }

    private void Awake()
    {
        Services = new GameServices(
            warningUI, processingIndicator, gameplayInputLock,
            examinationView, imagingProcessor, interventionProcessor);

        InjectAll(Services);
    }

    // Reaches every IServiceConsumer that already existed when the scene loaded.
    public void InjectAll(IGameServices services)
    {
        foreach (var behaviour in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (behaviour is IServiceConsumer consumer)
                consumer.Inject(services);
        }
    }

    // Call this after Instantiate()-ing anything at runtime (spawned patients,
    // machines, items) - the pass above only reaches objects present at scene
    // load, so dynamically created objects need to be wired up explicitly.
    public static void InjectInto(GameObject spawnedRoot, IGameServices services)
    {
        foreach (var consumer in spawnedRoot.GetComponentsInChildren<IServiceConsumer>(true))
            consumer.Inject(services);
    }
}
