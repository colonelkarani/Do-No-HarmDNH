using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GlobalDifferentialDB", menuName = "DoNoHarm/Database/DifferentialDatabase")]

public class DifferentialDatabase : ScriptableObject
{
    [Tooltip("This is your master list. Add every disease you want in your game here.")]
    public List<DifferentialData> allDifferentials = new List<DifferentialData>();

    public List<DifferentialData> GetBySystem(MedicalSystem system)
    {
        return allDifferentials.FindAll(d => d != null && d.system == system);
    }
}