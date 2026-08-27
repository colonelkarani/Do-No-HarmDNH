using UnityEngine;

public class PushableMachine : MonoBehaviour, IInteractable, IServiceConsumer
{
    public MachineType machineType;
    public string machineName = "ECG Machine";
    [SerializeField] private float pushOffsetDistance = 1.2f;
    [SerializeField] private float followSpeed = 6f;
    [SerializeField] private float dockRadius = 1.0f;
    [Header("Debug")]
    [SerializeField] private bool debugLogging = true;

    private Transform pusher;
    public HospitalStation DockedAtStation { get; private set; }
    private HospitalStation lastUndockedStation;
    private float undockCooldownUntil;
    [SerializeField] private float undockCooldownDuration = 0.5f;

    private IMachineRegistry _machines;
    private IStationRegistry _stations;

    public void Inject(IGameServices services)
    {
        _machines = services.Machines;
        _stations = services.Stations;
    }

    // Registration happens in Start(), not Awake()/OnEnable() - Unity
    // guarantees every object's Awake() runs before any object's Start(),
    // so this is safe even though GameBootstrapper injects in its own Awake().
    private void Start() => _machines?.Register(this);
    private void OnDestroy() => _machines?.Unregister(this);

    public void Interact(PlayerController player)
    {
        if (pusher != null) { pusher = null; return; }
        if (DockedAtStation != null)
        {
            lastUndockedStation = DockedAtStation;
            undockCooldownUntil = Time.time + undockCooldownDuration;
            DockedAtStation = null;
            pusher = player.transform;
            return;
        }
        pusher = player.transform;
        if (debugLogging) Debug.Log($"[{machineName}] Started pushing. machineType={machineType}, stations found in registry={_stations.AllStations.Count}");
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

        foreach (var station in _stations.AllStations)
        {
            if (inCooldown && station == lastUndockedStation) continue;
            Transform anchor = station.GetDockAnchor(machineType);
            if (anchor == null) continue;
            bool alreadyOccupied = _machines.FindDockedAt(station, machineType) != null;
            if (alreadyOccupied) continue;
            float distSqr = (anchor.position - transform.position).sqrMagnitude;
            if (distSqr <= bestDistSqr)
            {
                bestDistSqr = distSqr;
                bestStation = station;
                bestAnchor = anchor;
            }
        }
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
        if (_stations == null) return;
        foreach (var station in _stations.AllStations)
        {
            Transform anchor = station.GetDockAnchor(machineType);
            if (anchor == null) continue;
            bool occupied = _machines.FindDockedAt(station, machineType) != null;
            Gizmos.color = occupied ? Color.red : Color.green;
            Gizmos.DrawWireSphere(anchor.position, dockRadius);
            Gizmos.DrawSphere(anchor.position, 0.05f);
        }
    }
}
