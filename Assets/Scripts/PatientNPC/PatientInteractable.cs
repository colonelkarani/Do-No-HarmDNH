using System.Collections.Generic;
using UnityEngine;

public class PatientInteract : MonoBehaviour, IInteractable
{
    public PatientController patientController;
    [Header("Hospital Stations")]
    public List<HospitalStation> hospitalStations;

    
    [Header("UI")]
    [SerializeField] private StationSelectUI stationSelectUI;

    public void Interact()
    {
        if(hospitalStations == null || hospitalStations.Count ==0)return;

         if (stationSelectUI == null)
        {
            Debug.LogWarning($"{name}: no StationSelectUI assigned.");
            return;
        }
 
        stationSelectUI.Show(patientController, hospitalStations);     
    }

    private void SelectStation(List<HospitalStation> hospitalStations)
    {
        
    }


    public string GetInteractPrompt()
    {
         if (hospitalStations == null || hospitalStations.Count == 0){ return "No stations configured";}
         else
         {
        return $"Press E to choose station";
         }
    }
}
