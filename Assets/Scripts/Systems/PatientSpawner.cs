using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class PatientSpawner : MonoBehaviour
{
    [Header("Spawn Timing")]
    [SerializeField] private float minSpawnInterval = 30f;
    [SerializeField] private float maxSpawnInterval = 90f;

    [Header("Spawn Point")]
    [Tooltip("Must sit on the NavMesh — this is where new patients physically appear.")]
    [SerializeField] private Transform spawnPoint;

    [Header("Case Pool")]
    [SerializeField] private PatientCaseDatabase caseDatabase;
    [Tooltip("Untick if the same case is allowed to run on multiple patients at once.")]
    [SerializeField] private bool avoidDuplicateActiveCases = true;

    [Header("Initial Routing")]
    [Tooltip("Every newly spawned patient is auto-sent to the first free station of this type.")]
    [SerializeField] private StationType initialStationType = StationType.WaitingRoom;

    [Header("Debugging Mode")]
    public bool isDebugMode = true;

    private readonly List<PatientCondition> activeConditions = new List<PatientCondition>();

    private void OnEnable() => CaseOutcomeHandler.OnCaseClosed += HandleCaseClosed;
    private void OnDisable() => CaseOutcomeHandler.OnCaseClosed -= HandleCaseClosed;

    private void Start() => StartCoroutine(SpawnLoop());

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(minSpawnInterval, maxSpawnInterval));
            TrySpawnPatient();
        }
    }

    private void TrySpawnPatient()
    {
        if (caseDatabase == null || caseDatabase.allCases.Count == 0) return;

        CaseDefinition chosen = PickCase();
        if (chosen == null)
        {
            if(isDebugMode)Debug.LogWarning("[PatientSpawner] No available case to spawn right now — skipping this cycle.");
            return;
        }

        HospitalStation targetStation = FindFreeStation(initialStationType);
        if (targetStation == null)
        {
            if(isDebugMode)Debug.LogWarning($"[PatientSpawner] No free {initialStationType} station — skipping this cycle.");
            return;
        }

        if (chosen.compatibleModels == null || chosen.compatibleModels.Count == 0)
        {
            if(isDebugMode)Debug.LogError($"[PatientSpawner] '{chosen.condition?.conditionName}' has no compatible models assigned.");
            return;
        }

        GameObject modelPrefab = chosen.compatibleModels[UnityEngine.Random.Range(0, chosen.compatibleModels.Count)];
        GameObject instance = Instantiate(modelPrefab, spawnPoint.position, spawnPoint.rotation);

        var patient = instance.GetComponent<PatientController>();
        if (patient == null)
        {
            if(isDebugMode)Debug.LogError($"[PatientSpawner] Model prefab '{modelPrefab.name}' has no PatientController.");
            Destroy(instance);
            return;
        }

        patient.AssignCase(chosen.condition, chosen.profile);
        instance.name = $"Patient - {chosen.profile?.patientName ?? "Unknown"}";

        if (avoidDuplicateActiveCases)
            activeConditions.Add(chosen.condition);

        patient.OrderToStation(targetStation);   // no player — system-issued move
    }

    private CaseDefinition PickCase()
    {
        var pool = caseDatabase.allCases.FindAll(c =>
            c != null && c.condition != null && c.profile != null &&
            (!avoidDuplicateActiveCases || !activeConditions.Contains(c.condition)));
        return pool.Count == 0 ? null : pool[UnityEngine.Random.Range(0, pool.Count)];
    }

    private HospitalStation FindFreeStation(StationType type)
    {
        foreach (var station in HospitalStation.AllStations)
            if (station.stationType == type && !station.IsOccupied)
                return station;
        return null;
    }

    private void HandleCaseClosed(PatientCondition condition) => activeConditions.Remove(condition);
}