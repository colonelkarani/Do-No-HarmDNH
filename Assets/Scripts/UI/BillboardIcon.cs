using UnityEngine;

public class BillboardIcon : MonoBehaviour
{
    private Transform cam;
    private void Start() => cam = Camera.main.transform;
    private void LateUpdate() => transform.rotation = Quaternion.LookRotation(transform.position - cam.position);
}