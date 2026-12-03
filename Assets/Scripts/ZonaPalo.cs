using UnityEngine;

public class ZonaPalo : MonoBehaviour
{
    [SerializeField] private string tagPalo = "Palo";
    [SerializeField] private GameObject palo;

    private Rigidbody rbPalo;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private bool dentro = false;

    private void Awake()
    {
        rbPalo = palo.GetComponent<Rigidbody>();
        posicionInicial = palo.transform.position;
        rotacionInicial = palo.transform.rotation;
    }

    private void OnTriggerEnter(Collider other) { if (other.CompareTag(tagPalo)) dentro = true; }

    private void OnTriggerExit(Collider other) { if (other.CompareTag(tagPalo)) dentro = false; }

    private void Update() {
        rbPalo.isKinematic = dentro;
        if (dentro) {
            palo.transform.position = posicionInicial;
            palo.transform.rotation = rotacionInicial;
        }
    }
}