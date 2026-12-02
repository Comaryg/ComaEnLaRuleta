using UnityEngine;

public class ZonaPalo : MonoBehaviour
{
    [SerializeField] private string tagPalo = "Palo";
    [SerializeField] private Rigidbody palo;

    private bool dentro = false;

    private void OnTriggerEnter(Collider other) { if (other.CompareTag(tagPalo)) dentro = true; }

    private void OnTriggerExit(Collider other) { if (other.CompareTag(tagPalo)) dentro = false; }

    private void Update() {
        palo.isKinematic = dentro;
        if (dentro) {
            palo.transform.position = new Vector3(-5.25f, 0.884f, 6.9f);
            palo.transform.rotation = Quaternion.Euler(270f, 0f, 0f);
        }
    }
}