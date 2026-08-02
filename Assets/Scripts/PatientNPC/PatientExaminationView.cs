using UnityEngine;
using Unity.Cinemachine;

public class PatientExaminationView : MonoBehaviour
{
    [Header("Camera Prefab")]
    public GameObject examinationCameraPrefab; // The Cinemachine camera prefab

    [Header("Patient Reference")]
    public Transform patientTransform; // Set this before calling Spawn

    [Header("Examination Offsets")]
    [Tooltip("Local offset from the patient's pivot to the chest (e.g., (0, 1.2, 0) for an adult)")]
    public Vector3 chestLocalOffset = new Vector3(0, 1.2f, 0);

    [Tooltip("How far in front of the chest to place the camera (along patient's forward)")]
    public float distanceFromChest = 1.5f;

    [Tooltip("Extra vertical offset from the chest (along patient's up)")]
    public float verticalOffset = 0.3f;

    [Header("Mount position to place the chest")]
    public Transform cameraMountPoint;

    private GameObject activeCamera;

    public void SpawnExamCamera()
    {
        if (patientTransform == null)
        {
            Debug.LogError("PatientTransform is null! Cannot spawn camera.");
            return;
        }


        // Destroy any existing camera
        DestroyExamCamera();

        
        if (cameraMountPoint!=null)
        {
            activeCamera = Instantiate(examinationCameraPrefab, cameraMountPoint.position, cameraMountPoint.rotation);
            // if (activeCamera.TryGetComponent<CinemachineCamera>(out var V3Cam))
            // {
            //     V3Cam.
            // }
        }

        
    }

    public void DestroyExamCamera()
    {
        if (activeCamera != null)
        {
            Destroy(activeCamera);
            activeCamera = null;
        }
    }
}