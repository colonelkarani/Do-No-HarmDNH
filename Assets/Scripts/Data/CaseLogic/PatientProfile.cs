using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewPatientProfile", menuName = "DoNoHarm/Database/Patient Profile")]
public class PatientProfile : ScriptableObject
{
    [Header("Identity")]
    public string patientName;
    public int age;
    public BiologicalSex sex;

    [Header("Presentation")]
    [TextArea(2, 4)] public string nurseReport;
    [TextArea(1, 2)] public string chiefComplaint;

     [Header("Patient Safety Data")]
    [Tooltip("Allergen tags — matched against InterventionData.containsAllergens at runtime using exact enum comparison. No string matching.")]
    public List<AllergenTag> knownAllergies = new List<AllergenTag>();

    [Header("Clinical Background")]
    public List<string> pastMedicalHistory;
    [Header("Current Home Medications")]
    [Tooltip("Link to the InterventionData database so the game can check for drug interactions.")]
    public List<HomeMedication> currentHomeMedications = new List<HomeMedication>();

    [Header("Social History")]
    public bool isSmoker = false;
    public float alcoholUnitsPerWeek = 0f;
    public bool usesRecreationalDrugs = false;
}

[System.Serializable]
public class HomeMedication
{
    [Tooltip("The actual drug from your database")]
    public InterventionData medication;
    
    [Tooltip("How much they take at home (e.g., '500mg Twice Daily')")]
    public string dosageRegimen;
}