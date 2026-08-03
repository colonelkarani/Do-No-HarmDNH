using UnityEngine;

public class CameraFramingHelper : MonoBehaviour
{
    [Header("Targets")]
    [Tooltip("The point on the body you want the camera aimed at (e.g. chest marker)")]
    public Transform targetMarker;

    [Tooltip("The patient's ROOT object (not a bone) — used to decide which way 'in front' faces")]
    public Transform patientRoot;

    [Header("Camera Placement")]
    public float distanceFromPatient = 1.2f;
    public float heightOffset = 0.1f;

    [Header("Smoothing")]
    [Tooltip("How fast the camera glides to a new target when you click a different hotspot")]
    public float moveSpeed = 6f;
    public float rotateSpeed = 8f;

    [Header("Debug")]
    public bool showGizmo = true;

    void LateUpdate()
    {
        if (targetMarker == null || patientRoot == null) return;

        Vector3 markerPos = targetMarker.position;
        Vector3 rootForward = patientRoot.forward;

        Vector3 desiredPos = markerPos + rootForward * distanceFromPatient + Vector3.up * heightOffset;
        Quaternion desiredRot = Quaternion.LookRotation(markerPos - desiredPos, Vector3.up);

        // Smoothly glide instead of snapping — makes clicking between
        // hotspots feel like a camera move rather than a jump cut.
        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * moveSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * rotateSpeed);
    }

    void OnDrawGizmos()
    {
        if (!showGizmo || targetMarker == null || patientRoot == null) return;

        Vector3 markerPos = targetMarker.position;
        Vector3 rootForward = patientRoot.forward;
        Vector3 camPos = markerPos + rootForward * distanceFromPatient + Vector3.up * heightOffset;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(camPos, 0.05f);
        Gizmos.DrawLine(camPos, markerPos);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(markerPos, 0.03f);
    }
}