using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatientSpawner : MonoBehaviour, IServiceConsumer
{
    [Header("Spawn Timing")]
    [SerializeField] private float minSpawnInterval = 30f;
    [SerializeField] private float maxSpawnInterval = 90f;
    [Header("Spawn Point")]
    [SerializeField] private Transform spawnPoint;
    [Header("Case Pool")]
    [SerializeField] private PatientCaseDatabase caseDatabase;
    [SerializeField] private bool avoidDuplicateActiveCases = true;
    [Header("Initial Routing")]
    [SerializeField] private StationType initialStationType = StationType.WaitingRoom;
    [Header("Debugging Mode")]
    public bool isDebugMode = true;

    private readonly List<PatientCondition> activeConditions = new List<PatientCondition>();
    private IGameServices _services;

    public void Inject(IGameServices services) => _services = services;

    private void Start()
    {
        // Was: CaseOutcomeHandler.OnCaseClosed += ... (static event). Now an
        // instance event on the injected CaseLifecycle. Subscribing in
        // Start() (not OnEnable/Awake) guarantees Inject() has already run.
        _services.CaseLifecycle.OnCaseClosed += HandleCaseClosed;
        StartCoroutine(SpawnLoop());
    }

    private void OnDestroy()
    {
        if (_services != null) _services.CaseLifecycle.OnCaseClosed -= HandleCaseClosed;
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minSpawnInterval, maxSpawnInterval));
            TrySpawnPatient();
        }
    }

    private void TrySpawnPatient()
    {
        if (caseDatabase == null || caseDatabase.allCases.Count == 0) return;
        CaseDefinition chosen = PickCase();
        if (chosen == null)
        {
            if (isDebugMode) Debug.LogWarning("[PatientSpawner] No available case to spawn right now ??? skipping this cycle.");
            return;
        }
        HospitalStation targetStation = FindFreeStation(initialStationType);
        if (targetStation == null)
        {
            if (isDebugMode) Debug.LogWarning($"[PatientSpawner] No free {initialStationType} station ??? skipping this cycle.");
            return;
        }
        if (chosen.compatibleModels == null || chosen.compatibleModels.Count == 0)
        {
            if (isDebugMode) Debug.LogError($"[PatientSpawner] '{chosen.condition?.conditionName}' has no compatible models assigned.");
            return;
        }

        GameObject modelPrefab = chosen.compatibleModels[Random.Range(0, chosen.compatibleModels.Count)];
        GameObject instance = Instantiate(modelPrefab, spawnPoint.position, spawnPoint.rotation);

        // Spawned prefabs didn't exist when GameBootstrapper ran its initial
        // injection pass - wire up every IServiceConsumer under this instance now.
        GameBootstrapper.InjectInto(instance, _services);

        var patient = instance.GetComponent<PatientController>();
        if (patient == null)
        {
            if (isDebugMode) Debug.LogError($"[PatientSpawner] Model prefab '{modelPrefab.name}' has no PatientController.");
            Destroy(instance);
            return;
        }
        patient.AssignCase(chosen.condition, chosen.profile);
        instance.name = $"Patient - {chosen.profile?.patientName ?? "Unknown"}";
        if (avoidDuplicateActiveCases) activeConditions.Add(chosen.condition);
        patient.OrderToStation(targetStation);
    }

    private CaseDefinition PickCase()
    {
        var pool = caseDatabase.allCases.FindAll(c =>
            c != null && c.condition != null && c.profile != null &&
            (!avoidDuplicateActiveCases || !activeConditions.Contains(c.condition)));
        return pool.Count == 0 ? null : pool[Random.Range(0, pool.Count)];
    }

    private HospitalStation FindFreeStation(StationType type)
    {
        foreach (var station in _services.Stations.AllStations)
            if (station.stationType == type && !station.IsOccupied)
                return station;
        return null;
    }

    private void HandleCaseClosed(PatientCondition condition) => activeConditions.Remove(condition);
}
