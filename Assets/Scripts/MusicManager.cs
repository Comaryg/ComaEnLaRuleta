
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;

    void Awake()
    {
        // Si ya existe otro MusicManager, elimina el duplicado
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Guardamos esta instancia
        instance = this;

        // Evitamos que desaparezca al cambiar de escena
        DontDestroyOnLoad(gameObject);
    }
}
