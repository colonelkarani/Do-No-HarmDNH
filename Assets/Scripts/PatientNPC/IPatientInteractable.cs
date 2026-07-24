using System.Collections.Generic;
using UnityEngine;

public class PatientInteract : MonoBehaviour, IInteractable
{
    public PatientController patientController;
    [Header("Hospital Stations")]
    public List<HospitalStation> hospitalStations;
    private int CurrentStationIndex = 0;

    public void Interact()
    {
          if(hospitalStations == null || hospitalStations.Count ==0)return;
        HospitalStation target = hospitalStations[CurrentStationIndex];

        Debug.Log($"Ordering patient to: {target.name}");
        patientController.OrderToStation(target);
            
        CurrentStationIndex = (CurrentStationIndex+1)%hospitalStations.Count;        
    }


    public string GetInteractPrompt()
    {
         if (hospitalStations == null || hospitalStations.Count == 0){ return "No stations configured";}
         else
         {
        return $"Press E to order patient to {hospitalStations[CurrentStationIndex].stationType}";
         }
    }
}
