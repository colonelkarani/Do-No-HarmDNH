// =========================================================================
// FILE: PlayerInterventionLog.cs
// PURPOSE: Tracks every intervention administered to every patient this case.
//          The interaction checker and redose checker read from this at runtime.
//          Mirrors PlayerLabOrders — same singleton pattern, same per-patient tracking.
// =========================================================================

using System.Collections.Generic;
using UnityEngine;

public class PlayerInterventionLog : MonoBehaviour
{
    public static PlayerInterventionLog Instance { get; private set; }

    /// <summary>
    /// One record per administration event. Simple — no dosage tracking, no
    /// cumulative dose calculation. That's a future feature if needed.
    /// </summary>
    public struct GivenRecord
    {
        public InterventionData intervention;
        public float timeGiven; // Time.time when it was administered
    }

    // Keyed by PatientController so multiple patients in one case each have
    // their own independent history. If your game only has one patient active
    // at a time, this still works — just one entry in the dictionary.
    private Dictionary<PatientController, List<GivenRecord>> log = new Dictionary<PatientController, List<GivenRecord>>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Don't destroy on load — persists across scene transitions within a case.
            // If cases are single-scene, this doesn't matter but doesn't hurt.
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Called by InterventionExecutor after all checks pass and the drug is actually given.
    /// </summary>
    public void RecordGiven(PatientController patient, InterventionData intervention)
    {
        if (patient == null || intervention == null) return;

        if (!log.TryGetValue(patient, out var list))
        {
            list = new List<GivenRecord>();
            log[patient] = list;
        }

        list.Add(new GivenRecord
        {
            intervention = intervention,
            timeGiven = Time.time
        });
    }

    /// <summary>
    /// Returns ALL interventions given to this patient, in chronological order.
    /// Used by the interaction checker to build the "already in system" list.
    /// </summary>
    public List<GivenRecord> GetHistory(PatientController patient)
    {
        if (patient == null) return new List<GivenRecord>();
        return log.TryGetValue(patient, out var list) ? list : new List<GivenRecord>();
    }

    /// <summary>
    /// Returns seconds since this specific intervention was last given to this patient.
    /// Null if it's never been given — useful for the redose check to distinguish
    /// "never given" (allow) from "given 3 seconds ago" (block).
    /// </summary>
    public float? TimeSinceLastGiven(PatientController patient, InterventionData intervention)
    {
        if (patient == null || intervention == null) return null;

        var history = GetHistory(patient);
        // Walk backwards — most recent first
        for (int i = history.Count - 1; i >= 0; i--)
        {
            if (history[i].intervention == intervention)
                return Time.time - history[i].timeGiven;
        }
        return null; // Never given
    }

    /// <summary>
    /// Clears history for one patient. Call when a new case starts or when
    /// transitioning between patients in a multi-patient scenario.
    /// </summary>
    public void ClearForPatient(PatientController patient)
    {
        if (patient != null)
            log.Remove(patient);
    }

    /// <summary>
    /// Clears ALL patient histories. Call between cases.
    /// </summary>
    public void ClearAll()
    {
        log.Clear();
    }
}