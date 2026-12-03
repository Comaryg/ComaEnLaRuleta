using System;
using UnityEngine;
using TMPro;

public class Temporizador : MonoBehaviour
{
    public static Temporizador Instance;

    // Estos dos datos se conservan al cambiar de sala
    static float tiempoGuardado = -1f;      // -1 = la partida aún no ha empezado
    static bool partidaTerminada = false;   // true = ya ganó o perdió

    // Se reinician cada vez que le das a Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReiniciarDatos()
    {
        tiempoGuardado = -1f;
        partidaTerminada = false;
    }

    [Header("Configuración UI")]
    public TextMeshProUGUI textoTemporizador;

    [Header("Sprites de fin")]
    public Sprite spriteGanar;
    public Sprite spritePerder;

    [Header("Colocación delante del usuario")]
    public Transform camaraUsuario;        // si está vacío, usa la cámara de la sala
    public float distancia = 0.7f;
    public float anchoEnMetros = 1f;
    public bool seguirLaVista = true;      // la pantalla final se mantiene delante aunque gires la cabeza
    public float suavizado = 6f;           // más alto = sigue la vista más rápido

    [Header("Configuración de Tiempo")]
    public float tiempoInicial = 600f;
    public bool iniciarAlComenzar = true;

    private float tiempoRestante;
    private bool estaCorriendo = false;
    private SpriteRenderer pantallaFinal;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        GameObject obj = new GameObject("PantallaFinal");
        pantallaFinal = obj.AddComponent<SpriteRenderer>();
        obj.SetActive(false);

        // Material que se dibuja por encima de todo, para que una pared no tape la pantalla final
        Shader siempreDelante = Shader.Find("ComaEnLaRuleta/SpriteSiempreDelante");
        if (siempreDelante != null)
            pantallaFinal.sharedMaterial = new Material(siempreDelante);
        else
            Debug.LogWarning("Temporizador: no se encuentra el shader SpriteSiempreDelante, la pantalla final puede quedar tapada");

        BuscarCamara();

        // Sala 1: tiempo completo. Salas 2 y 3: el tiempo que quedaba.
        tiempoRestante = (tiempoGuardado < 0f) ? tiempoInicial : tiempoGuardado;
        ActualizarTextoUI();

        if (iniciarAlComenzar && !partidaTerminada)
            Iniciar();
    }

    void Update()
    {
        if (!estaCorriendo || partidaTerminada) return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0)
        {
            tiempoRestante = 0;
            Perder();
        }

        tiempoGuardado = tiempoRestante;   // se guarda para la siguiente sala
        ActualizarTextoUI();
    }

    private void ActualizarTextoUI()
    {
        TimeSpan tiempo = TimeSpan.FromSeconds(tiempoRestante);
        textoTemporizador.text = string.Format("{0:00}:{1:00}",
            tiempo.Minutes,
            tiempo.Seconds);
    }

    public void Iniciar()
    {
        if (tiempoRestante > 0 && !partidaTerminada)
            estaCorriendo = true;
    }

    // Lo llama el TriggerFinal de la sala 3
    public void Ganar()
    {
        if (partidaTerminada)
        {
            Debug.Log("Temporizador: Ganar() ignorado, la partida ya había terminado");
            return;
        }

        partidaTerminada = true;
        estaCorriendo = false;
        MostrarDelanteDelUsuario(spriteGanar);
    }

    private void Perder()
    {
        if (partidaTerminada) return;

        partidaTerminada = true;
        estaCorriendo = false;
        tiempoRestante = 0;
        tiempoGuardado = 0;
        ActualizarTextoUI();
        MostrarDelanteDelUsuario(spritePerder);
    }

    // Por si más adelante hacéis un botón de "Reintentar"
    public static void ReiniciarPartida()
    {
        tiempoGuardado = -1f;
        partidaTerminada = false;
    }

    // Usa siempre el ojo central del Camera Rig (en las salas hay dos objetos con tag MainCamera)
    private void BuscarCamara()
    {
        if (camaraUsuario != null) return;

        var rig = FindFirstObjectByType<OVRCameraRig>();
        if (rig != null && rig.centerEyeAnchor != null)
            camaraUsuario = rig.centerEyeAnchor;
        else if (Camera.main != null)
            camaraUsuario = Camera.main.transform;
    }

    private void MostrarDelanteDelUsuario(Sprite sprite)
    {
        BuscarCamara();
        if (sprite == null || camaraUsuario == null)
        {
            Debug.LogWarning($"Temporizador: no se puede mostrar la pantalla final (sprite={(sprite != null)}, camara={(camaraUsuario != null)})");
            return;
        }

        pantallaFinal.sprite = sprite;
        pantallaFinal.sortingOrder = 1000;

        float escala = anchoEnMetros / sprite.bounds.size.x;
        pantallaFinal.transform.localScale = Vector3.one * escala;

        ColocarDelante(1f);   // aparece de golpe justo delante
        pantallaFinal.gameObject.SetActive(true);
    }

    void LateUpdate()
    {
        if (!seguirLaVista || pantallaFinal == null || !pantallaFinal.gameObject.activeSelf || camaraUsuario == null)
            return;

        ColocarDelante(1f - Mathf.Exp(-suavizado * Time.deltaTime));
    }

    // t = 1 la coloca directamente; t < 1 la acerca suavemente a su sitio
    private void ColocarDelante(float t)
    {
        Vector3 adelante = Vector3.ProjectOnPlane(camaraUsuario.forward, Vector3.up).normalized;
        if (adelante == Vector3.zero) adelante = camaraUsuario.forward;

        Vector3 posicion = camaraUsuario.position + adelante * distancia;
        Quaternion rotacion = Quaternion.LookRotation(adelante, Vector3.up);

        Transform tr = pantallaFinal.transform;
        tr.position = Vector3.Lerp(tr.position, posicion, t);
        tr.rotation = Quaternion.Slerp(tr.rotation, rotacion, t);
    }

    [ContextMenu("Probar Ganar")]
    void ProbarGanar() { Ganar(); }

    [ContextMenu("Probar Perder")]
    void ProbarPerder() { tiempoRestante = 0; }
}