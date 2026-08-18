using UnityEngine;

public static class DiagnosticAccuracyRoller
{
    /// Returns whether this test should read POSITIVE/ABNORMAL, given whether the patient
    /// truly has the target condition and this test's accuracy stats.
    ///
    /// sensitivity = P(test positive | condition present)  -> governs false negatives
    /// specificity = P(test negative | condition absent)   -> governs false positives
    public static bool RollResult(bool conditionActuallyPresent, float sensitivity, float specificity)
    {
        if (conditionActuallyPresent)
            return Random.value < sensitivity;          // true positive vs. false negative
        else
            return Random.value < (1f - specificity);   // false positive vs. true negative
    }
}