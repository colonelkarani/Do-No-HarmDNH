using System.Collections.Generic;

public interface IStationRegistry
{
    void Register(HospitalStation s);
    void Unregister(HospitalStation s);
    IReadOnlyList<HospitalStation> AllStations { get; }
}

// Replaces HospitalStation.AllStations (the old static list + static
// property). Same rationale as MachineRegistry.
public class StationRegistry : IStationRegistry
{
    private readonly List<HospitalStation> _all = new();
    public IReadOnlyList<HospitalStation> AllStations => _all;

    public void Register(HospitalStation s) => _all.Add(s);
    public void Unregister(HospitalStation s) => _all.Remove(s);
}
