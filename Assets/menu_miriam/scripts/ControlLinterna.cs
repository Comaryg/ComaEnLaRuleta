using UnityEngine;
using UnityEngine.UI;

public class ControlLinterna : MonoBehaviour
{
    // Se conserva al cambiar de sala
    static bool encendida = false;

    // Empieza apagada cada vez que le das a Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReiniciarDatos() { encendida = false; }

    [Header("Interruptor")]
    public Toggle toggleLinterna;
    public Image fondo;
    public Image imagenBolita;

    [Header("Posición X de la bolita")]
    public float posicionXApagado = -9.29f;
    public float posicionXEncendido = 9.29f;

    [Header("Colores del interruptor")]
    public Color fondoApagado = new Color(0.3f, 0.3f, 0.3f);
    public Color fondoEncendido = new Color(1f, 0.8f, 0.2f);
    public Color bolitaApagada = new Color(0.8f, 0.8f, 0.8f);
    public Color bolitaEncendida = Color.white;

    [Header("Animación")]
    public float velocidad = 10f;

    [Header("Luz")]
    public float intensidad = 3f;
    public float alcance = 15f;
    public float angulo = 45f;
    public Color color = Color.white;

    Light luz;

    void Start()
    {
        CrearLuz();

        toggleLinterna.isOn = encendida;   // estado que traía de la sala anterior
        toggleLinterna.onValueChanged.AddListener(Cambiar);

        Aplicar();
        AnimarInterruptor(true);           // colocado en su sitio sin animación
    }

    void Update()
    {
        AnimarInterruptor(false);          // animación suave

        // LUZ EN DIRECTO: aplica los valores del Inspector a la luz en cada frame
        if (luz != null)
        {
            luz.intensity = intensidad;
            luz.range = alcance;
            luz.spotAngle = angulo;
            luz.color = color;
        }
    }

    void CrearLuz()
    {
        // Usa el ojo central del Camera Rig (en las salas hay dos objetos con tag MainCamera)
        Transform cabeza = null;
        var rig = FindFirstObjectByType<OVRCameraRig>();
        if (rig != null && rig.centerEyeAnchor != null)
            cabeza = rig.centerEyeAnchor;
        else if (Camera.main != null)
            cabeza = Camera.main.transform;

        if (cabeza == null)
        {
            Debug.LogWarning("No encuentro la cámara (revisa que CenterEyeAnchor tenga la etiqueta MainCamera)");
            return;
        }

        GameObject obj = new GameObject("Linterna");
        obj.transform.SetParent(cabeza, false);

        luz = obj.AddComponent<Light>();
        luz.type = LightType.Spot;
        luz.intensity = intensidad;
        luz.range = alcance;
        luz.spotAngle = angulo;
        luz.color = color;
    }

    public void Cambiar(bool valor)
    {
        encendida = valor;
        Aplicar();
    }

    void Aplicar()
    {
        if (luz != null) luz.enabled = encendida;
    }

    void AnimarInterruptor(bool inmediato)
    {
        float t = inmediato ? 1f : Time.unscaledDeltaTime * velocidad;

        RectTransform rt = imagenBolita.rectTransform;
        float xDestino = encendida ? posicionXEncendido : posicionXApagado;
        float x = Mathf.Lerp(rt.anchoredPosition.x, xDestino, t);
        rt.anchoredPosition = new Vector2(x, rt.anchoredPosition.y);   // la Y no se toca

        fondo.color = Color.Lerp(fondo.color, encendida ? fondoEncendido : fondoApagado, t);
        imagenBolita.color = Color.Lerp(imagenBolita.color, encendida ? bolitaEncendida : bolitaApagada, t);
    }

    [ContextMenu("Probar linterna")]
    void Probar()
    {
        toggleLinterna.isOn = !encendida;
    }
}