using UnityEngine;
using Unity.Cinemachine; 

public class PatientExaminationView : MonoBehaviour
{
    public GameObject ExaminationCameraPrefab; 
         // 1. Spawn the camera prefab into the scene
    public Transform patientTransform; // The target you want to track
    public Transform cameraSpawnLocation;

    private GameObject activeSpawnedCamera;
    

    public void SpawnExamCamera()
    {
        Vector3 backwardDirection = -transform.forward;
        Quaternion backwardRotation = Quaternion.LookRotation(backwardDirection);   
 
         // 1. Spawn the camera prefab into the scene
        activeSpawnedCamera = Instantiate(ExaminationCameraPrefab, cameraSpawnLocation.position,Quaternion.Euler(0,180,0));

        // 2. Assign the tracking targets based on your Cinemachine version
        
        if (activeSpawnedCamera.TryGetComponent<CinemachineCamera>(out CinemachineCamera v3Cam))
        {
            v3Cam.Follow = null;
            v3Cam.LookAt = patientTransform;
            v3Cam.Priority = 1;
        }
    }

    
          public void DestroyExamCamera()
    {
        if (activeSpawnedCamera != null)
        {
            Destroy(activeSpawnedCamera);
            activeSpawnedCamera = null;
        }else
        {
            Debug.Log("No active spawned camera to destroy");
        }
    }
}
