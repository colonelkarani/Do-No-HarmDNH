using System.Collections.Generic;

public interface IMachineRegistry
{
    void Register(PushableMachine m);
    void Unregister(PushableMachine m);
    PushableMachine FindDockedAt(HospitalStation station, MachineType type);
}

// Replaces the old `static readonly List<PushableMachine> all`. That static
// list was shared by the whole process - two concurrent sessions/matches
// would silently share one machine list. This is owned by GameServices instead.
public class MachineRegistry : IMachineRegistry
{
    private readonly List<PushableMachine> _all = new();

    public void Register(PushableMachine m) => _all.Add(m);
    public void Unregister(PushableMachine m) => _all.Remove(m);

    public PushableMachine FindDockedAt(HospitalStation station, MachineType type)
    {
        if (station == null) return null;
        return _all.Find(m => m.DockedAtStation == station && m.machineType == type);
    }
}
