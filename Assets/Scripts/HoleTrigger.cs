using UnityEngine;

public class HoleTrigger : MonoBehaviour
{
    [SerializeField] PoolManager manager;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;

        // Evita doble disparo: Destroy no es inmediato, ocurre al final del frame
        other.enabled = false;

        manager.BallPocketed(other.gameObject.name);
        Destroy(other.gameObject);
    }

    
}
