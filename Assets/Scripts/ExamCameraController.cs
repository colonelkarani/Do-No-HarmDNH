using UnityEngine;

public class ExamCameraController : MonoBehaviour
{
    [Header("Settings")]
    public float distanceFromPatient = 1.5f;
    public Vector3 chestOffset = new Vector3(0f, 1.2f, 0f);
    public float heightOffset = 0.3f; // extra height above chest for camera position

    private Transform patient;
    private Vector3 targetChestWorld;

    public void Initialize(Transform patientTransform)
    {
        patient = patientTransform;
    }

    void LateUpdate()
    {
        if (patient == null) return;

        // Compute chest world position
        targetChestWorld = patient.position + chestOffset;

        // Compute camera position: in front of patient at chest height plus slight above
        Vector3 cameraPos = patient.position + patient.forward * distanceFromPatient + chestOffset + Vector3.up * heightOffset;
        transform.position = cameraPos;

        // Look at chest
        transform.LookAt(targetChestWorld);
    }
}