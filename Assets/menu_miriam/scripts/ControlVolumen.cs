using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControlVolumen : MonoBehaviour
{
    // Se conserva al cambiar de sala
    static float volumenGuardado = 0f;

    // Vuelve al 100% cada vez que le das a Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReiniciarDatos()
    {
        volumenGuardado = 1f;
    }

    public AudioSource musica;         // la música de ESTA sala
    public Slider sliderVolumen;
    public TMP_Text textoPorcentaje;   

    void Start()
    {
        // Si no se asigna, usa la música del MusicManager (pasa de sala en sala con DontDestroyOnLoad)
        if (musica == null)
        {
            var manager = FindFirstObjectByType<MusicManager>();
            if (manager != null)
                musica = manager.GetComponent<AudioSource>();
        }

        sliderVolumen.minValue = 0f;
        sliderVolumen.maxValue = 1f;
        sliderVolumen.value = volumenGuardado;   // sala 1: 100%. Siguientes: lo que eligió el jugador

        if (musica != null)
            musica.volume = volumenGuardado;
        ActualizarTexto(volumenGuardado);

        sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
    }

    public void CambiarVolumen(float valor)
    {
        volumenGuardado = valor;
        if (musica != null)
            musica.volume = valor;
        ActualizarTexto(valor);
    }

    void ActualizarTexto(float valor)
    {
        if (textoPorcentaje != null)
            textoPorcentaje.text = Mathf.RoundToInt(valor * 100) + "%";
    }
}