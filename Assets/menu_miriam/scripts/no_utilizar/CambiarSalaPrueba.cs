using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarSalaPrueba : MonoBehaviour
{
    [ContextMenu("Ir a la siguiente sala")]
    public void Siguiente()
    {
        int siguiente = SceneManager.GetActiveScene().buildIndex + 1;
        if (siguiente < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(siguiente);
    }
}