using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Career Stats")]
    public int reputation = 100;
    public int burnout = 0;

    public event System.Action OnStatsChanged;

    public void ApplyPenalty(int reputationDelta, int burnoutDelta)
    {
        reputation += reputationDelta;
        burnout = Mathf.Max(0, burnout + burnoutDelta);
        OnStatsChanged?.Invoke();
    }
}