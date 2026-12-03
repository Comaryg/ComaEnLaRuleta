using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    [SerializeField] private string nombreEscena;
    [SerializeField] private bool activarAlEntrarEnZona = true;
    [SerializeField] private string tagJugador = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (!activarAlEntrarEnZona) return;

        if (other.CompareTag(tagJugador))
            Cambiar();
    }

    public void Cambiar()
    {
        SceneManager.LoadScene(nombreEscena);
    }
}