using UnityEngine;
using UnityEngine.SceneManagement;

public class ColocarCanvasEnSala : MonoBehaviour
{
    public string nombrePunto = "PuntoCanvas";

    void OnEnable() { SceneManager.sceneLoaded += AlCargarSala; }
    void OnDisable() { SceneManager.sceneLoaded -= AlCargarSala; }

    void AlCargarSala(Scene escena, LoadSceneMode modo)
    {
        GameObject punto = GameObject.Find(nombrePunto);
        if (punto == null)
        {
            Debug.LogWarning("No hay ningún " + nombrePunto + " en esta sala");
            return;
        }
        transform.SetPositionAndRotation(punto.transform.position, punto.transform.rotation);
    }
}