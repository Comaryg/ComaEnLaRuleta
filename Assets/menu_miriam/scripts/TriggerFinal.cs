using UnityEngine;

public class TriggerFinal : MonoBehaviour
{
    public Transform jugador;   // si lo dejas vacío, usa la cámara (CenterEyeAnchor)

    Collider zona;
    bool activado = false;

    void Start()
    {
        zona = GetComponent<Collider>();
        if (jugador == null && Camera.main != null)
            jugador = Camera.main.transform;
    }

    void Update()
    {
        if (activado || jugador == null) return;

        Vector3 p = jugador.position;
        Bounds b = zona.bounds;

        // Solo mira si está dentro en horizontal (da igual la altura)
        if (p.x >= b.min.x && p.x <= b.max.x &&
            p.z >= b.min.z && p.z <= b.max.z)
        {
            Activar();
        }
    }

    // Por si la cabeza cruza la zona muy rápido entre dos frames (la zona es fina)
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            Activar();
    }

    void Activar()
    {
        if (activado) return;
        activado = true;
        Debug.Log("El jugador ha llegado al final");

        if (Temporizador.Instance != null)
            Temporizador.Instance.Ganar();
        else
            Debug.LogWarning("TriggerFinal: no hay Temporizador en la escena");
    }
}