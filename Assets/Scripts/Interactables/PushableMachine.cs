using UnityEngine;

public class PushableMachine : MonoBehaviour, IInteractable
{
    public MachineType machineType;
    public string machineName = "ECG Machine";
    [SerializeField] private float pushOffsetDistance = 1.2f;
    [SerializeField] private float followSpeed = 6f;
    [Tooltip("How close the machine must get to a station's dock anchor before it auto-locks in while being pushed.")]
    [SerializeField] private float dockRadius = 1.0f;

    [Header("Debug")]
    [SerializeField] private bool debugLogging = true;

    private Transform pusher;
    public HospitalStation DockedAtStation { get; private set; }

    //Undock Cooldown
    private HospitalStation lastUndockedStation;
    private float undockCooldownUntil;
    [SerializeField] private float undockCooldownDuration = 0.5f;

    private void Awake() => MachineRegistry.Register(this);
    private void OnDestroy() => MachineRegistry.Unregister(this);

public void Interact(PlayerController player)
{
    if (pusher != null)
    {
        pusher = null;
        return;
    }
   if (DockedAtStation != null)
    {
        lastUndockedStation = DockedAtStation;
        undockCooldownUntil = Time.time + undockCooldownDuration;
        DockedAtStation = null;
        pusher = player.transform;
        return;
    }

    pusher = player.transform;
    if (debugLogging) Debug.Log($"[{machineName}] Started pushing. machineType={machineType}, stations found in registry={HospitalStation.AllStations.Count}");
}



    private void Update()
    {
        if (pusher == null) return;

        var dock = FindNearestAvailableDock(logDebug: debugLogging);
        if (dock.station != null)
        {
            transform.position = dock.anchor.position;
            transform.rotation = dock.anchor.rotation;
            DockedAtStation = dock.station;
            pusher = null;
            if (debugLogging) Debug.Log($"[{machineName}] DOCKED at {dock.station.name}");
            WarningUI.Instance?.ShowWarning($"{machineName} docked.");
            return;
        }

        Vector3 targetPos = pusher.position + pusher.forward * pushOffsetDistance;
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, pusher.rotation, Time.deltaTime * followSpeed);
    }

    private (HospitalStation station, Transform anchor) FindNearestAvailableDock(bool logDebug = false)
    {
        HospitalStation bestStation = null;
        Transform bestAnchor = null;
        float bestDistSqr = dockRadius * dockRadius;

        bool inCooldown = Time.time < undockCooldownUntil;

        int stationsChecked = 0;
        int stationsWithMatchingAnchor = 0;

        foreach (var station in HospitalStation.AllStations)
        {
            stationsChecked++;

            if (inCooldown && station == lastUndockedStation) continue; // <-- key line

            Transform anchor = station.GetDockAnchor(machineType);
            if (anchor == null) continue;

            stationsWithMatchingAnchor++;
            bool alreadyOccupied = MachineRegistry.FindDockedAt(station, machineType) != null;
            float dist = Vector3.Distance(anchor.position, transform.position);

            if (logDebug && Time.frameCount % 30 == 0)
                Debug.Log($"[{machineName}] -> {station.name} anchor dist={dist:F2} (need <= {dockRadius}) occupied={alreadyOccupied}");

            if (alreadyOccupied) continue;

            float distSqr = (anchor.position - transform.position).sqrMagnitude;
            if (distSqr <= bestDistSqr)
            {
                bestDistSqr = distSqr;
                bestStation = station;
                bestAnchor = anchor;
            }
        }

        if (logDebug && Time.frameCount % 30 == 0)
            Debug.Log($"[{machineName}] Checked {stationsChecked} stations in registry, {stationsWithMatchingAnchor} had a dock anchor for {machineType}.");

        return (bestStation, bestAnchor);
    }

public string GetInteractPrompt(PlayerController player)
{
    if (pusher != null) return "Walk it near a bay to dock -- or press E to set it down";
    if (DockedAtStation != null) return $"Press E to undock {machineName}";
    return $"Press E to push {machineName}";
}
    private void OnDrawGizmos()
    {
        foreach (var station in HospitalStation.AllStations)
        {
            Transform anchor = station.GetDockAnchor(machineType);
            if (anchor == null) continue;
            bool occupied = MachineRegistry.FindDockedAt(station, machineType) != null;
            Gizmos.color = occupied ? Color.red : Color.green;
            Gizmos.DrawWireSphere(anchor.position, dockRadius);
            Gizmos.DrawSphere(anchor.position, 0.05f);
        }
    }
}