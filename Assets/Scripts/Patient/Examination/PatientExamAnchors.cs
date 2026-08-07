using UnityEngine;
using System.Collections.Generic;

public class PatientExamAnchors : MonoBehaviour
{
    [System.Serializable]
    public class ExamAnchor
    {
        public string id; // e.g. "Chest", "Abdomen", "Throat"
        public Transform cameraPosition; // where the camera sits
        public Transform lookAtTarget;   // what it looks at
    }

    public List<ExamAnchor> anchors = new List<ExamAnchor>();

    public ExamAnchor GetAnchor(string id) => anchors.Find(a => a.id == id);
}