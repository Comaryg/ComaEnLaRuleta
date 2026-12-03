using UnityEngine;
using TMPro;

public class ControlMonedas : MonoBehaviour
{
    public static ControlMonedas Instance;

    // Se conserva al cambiar de sala
    static int monedasGuardadas = -1;   // -1 = la partida aún no ha empezado

    // Se reinicia cada vez que le das a Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReiniciarDatos() { monedasGuardadas = -1; }

    [Header("Configuración")]
    public int monedasIniciales = 10;     // solo se usa al empezar la partida (sala 1)
    public TextMeshProUGUI textoMonedas;

    public int Cantidad => monedasGuardadas;

    void Awake()
    {
        Instance = this;

        if (monedasGuardadas < 0)
            monedasGuardadas = monedasIniciales;   // sala 1: las iniciales
                                                   // salas 2 y 3: las que traía
        ActualizarTexto();
    }

    // El jugador consigue monedas
    public void Sumar(int cantidad)
    {
        if (cantidad <= 0) return;
        monedasGuardadas += cantidad;
        ActualizarTexto();
    }

    // El jugador gasta monedas. Devuelve false si no tiene suficientes (y no gasta nada).
    public bool Gastar(int cantidad)
    {
        if (cantidad <= 0) return true;
        if (monedasGuardadas < cantidad) return false;

        monedasGuardadas -= cantidad;
        ActualizarTexto();
        return true;
    }

    // Por si solo queréis comprobar sin gastar
    public bool TieneSuficientes(int cantidad)
    {
        return monedasGuardadas >= cantidad;
    }

    void ActualizarTexto()
    {
        if (textoMonedas != null)
            textoMonedas.text = "x" + monedasGuardadas;
    }

    // Pruebas desde el Inspector (clic derecho en el componente)
    [ContextMenu("Probar +1 moneda")]
    void ProbarSumar() { Sumar(1); }

    [ContextMenu("Probar -1 moneda")]
    void ProbarGastar()
    {
        if (!Gastar(1)) Debug.Log("No hay monedas suficientes");
    }
}