using System.Collections.Generic;
using UnityEngine;

public class PlayerStatsPanel : MonoBehaviour
{
    private enum StatType { Reputation, Burnout }

    [System.Serializable]
    private class StatSlot
    {
        public StatType type;
        public string label;
        public StatBarWidget widget;

        // Runtime-only — not authored, just tracked so we can compute a delta on change.
        [System.NonSerialized] public int lastValue = int.MinValue;
    }

    [Tooltip("Leave empty to resolve from the same player hierarchy automatically.")]
    [SerializeField] private PlayerStats stats;

    [SerializeField] private List<StatSlot> slots = new List<StatSlot>();

    private void Awake()
    {
        if (stats == null) stats = GetComponentInParent<PlayerStats>();
    }

    private void OnEnable()
    {
        if (stats == null) return;
        stats.OnStatsChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (stats != null) stats.OnStatsChanged -= Refresh;
    }

    private void Refresh()
    {
        foreach (var slot in slots)
        {
            if (slot.widget == null) continue;

            int current;
            float healthFraction;
            bool highIsBad;

            switch (slot.type)
            {
                case StatType.Reputation:
                    current = stats.reputation;
                    healthFraction = Mathf.InverseLerp(PlayerStats.MinReputation, PlayerStats.MaxReputation, current);
                    highIsBad = false;
                    break;
                case StatType.Burnout:
                    current = stats.burnout;
                    healthFraction = 1f - Mathf.InverseLerp(PlayerStats.MinBurnout, PlayerStats.MaxBurnout, current);
                    highIsBad = true;
                    break;
                default:
                    continue;
            }

            slot.widget.SetLabel(slot.label);
            slot.widget.SetValue(current, healthFraction);

            if (slot.lastValue != int.MinValue)
            {
                int delta = current - slot.lastValue;
                bool isGood = highIsBad ? delta < 0 : delta > 0;
                slot.widget.ShowDelta(delta, isGood);
            }
            slot.lastValue = current;
        }
    }
}