using UnityEngine;

public class PersistirEntreEscenas : MonoBehaviour
{
    static PersistirEntreEscenas instancia;

    void Awake()
    {
        if (instancia != null) { Destroy(gameObject); return; }
        instancia = this;
        DontDestroyOnLoad(gameObject);
    }
}