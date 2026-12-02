using UnityEngine;

public class ZonaPalo : MonoBehaviour
{
    [SerializeField] private string tagPalo = "putter";
    [SerializeField] private Rigidbody palo;

    private bool dentro = false;

    private void OnTriggerEnter(Collider other) { if (other.CompareTag(tagPalo)) dentro = true; }

    private void OnTriggerExit(Collider other) { if (other.CompareTag(tagPalo)) dentro = false; }

    private void Update() {
        palo.isKinematic = dentro;
        if (dentro) {
            palo.transform.position = new Vector3(2.719f, 1.038f, 13.464f);
            palo.transform.rotation = Quaternion.Euler(270f, 0f, 0f);
        }
    }
}