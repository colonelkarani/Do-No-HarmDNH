using UnityEngine;
using Unity.Cinemachine;

public class PatientExaminationView : MonoBehaviour
{
    public GameObject ExaminationCameraPrefab;
    public Transform patientTransform;       // set this before spawning

    public GameObject activeSpawnedCamera;

    public void SpawnExamCamera()
    {
        if (patientTransform == null)
        {
            Debug.LogWarning("No patient transform set. Cannot spawn exam camera.");
            return;
        }

        // Destroy any existing camera
        DestroyExamCamera();

        // Spawn the camera prefab at a good position (behind and above)
        Vector3 spawnPos = patientTransform.position - patientTransform.forward * 1.5f + Vector3.up * 1.2f;
        activeSpawnedCamera = Instantiate(ExaminationCameraPrefab, spawnPos, Quaternion.identity);

        if (activeSpawnedCamera.TryGetComponent<CinemachineCamera>(out var v3Cam))
        {
            // In Cinemachine 3, use TrackingTarget
            v3Cam.Target.TrackingTarget = patientTransform;
            v3Cam.Priority = 100; // activate this camera
        }
    }

    public void DestroyExamCamera()
    {
        if (activeSpawnedCamera != null)
        {
            Destroy(activeSpawnedCamera);
            activeSpawnedCamera = null;
        }
    }
}