using System.Collections.Generic;
// MachineRegistry.cs
public static class MachineRegistry
{
    private static readonly List<PushableMachine> all = new List<PushableMachine>();
    public static void Register(PushableMachine m) => all.Add(m);
    public static void Unregister(PushableMachine m) => all.Remove(m);

    public static PushableMachine FindDockedAt(HospitalStation station, MachineType type)
    {
        if (station == null) return null;
        return all.Find(m => m.DockedAtStation == station && m.machineType == type);
    }
}