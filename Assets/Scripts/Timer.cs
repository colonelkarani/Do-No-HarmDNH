using UnityEngine;
using TMPro;
using System.Collections;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public int TimeToComplete = 30;

    void Start()
    {
        StartCoroutine(DisplayTimerCoroutine());
    }

    private IEnumerator DisplayTimerCoroutine()
    {
        // Fix 1: Change condition to i >= 1 so the loop runs while counting down
        for (int i = TimeToComplete; i >= 1; i--)
        {
            // Fix 2: Display 'i' (the changing loop value) instead of TimeToComplete
            timerText.text = $"{i}";
            
            yield return new WaitForSeconds(1);
        }

        // 3. This executes automatically as soon as the loop ends (when i becomes 0)
        timerText.text = "GO TO FUCKING SLEEEP";
    }
}

