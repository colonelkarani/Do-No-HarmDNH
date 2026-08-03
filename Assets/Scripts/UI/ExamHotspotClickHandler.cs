using UnityEngine;
using UnityEngine.InputSystem;

public class ExamHotspotClickHandler : MonoBehaviour
{
    [SerializeField] private Camera examCamera;      // the exam camera's own Camera component
    [SerializeField] private LayerMask hotspotLayer;
    [SerializeField] private InputActionReference clickAction;

    private void OnEnable()  => clickAction.action.Enable();
    private void OnDisable() => clickAction.action.Disable();

    private void Update()
    {
        if (!clickAction.action.WasPressedThisFrame()) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Ray ray = examCamera.ScreenPointToRay(screenPos);

        if (Physics.Raycast(ray, out RaycastHit hit, 10f, hotspotLayer))
        {
            var hotspot = hit.collider.GetComponent<ExamHotspot>();
            if (hotspot != null)
                PatientExaminationView.Instance.MoveCameraToRegion(hotspot.region);
        }
    }
}