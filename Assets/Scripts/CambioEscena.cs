using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    [SerializeField] private string nombreEscena;
    [SerializeField] private bool activarAlEntrarEnZona = true;
    [SerializeField] private string tagJugador = "Player";

    // Se activa al cambiar de escena desde este script para recolocar al jugador
    // sobre el Camera Rig de la escena nueva.
    private static bool recolocarTrasCarga;

    private void OnTriggerEnter(Collider other)
    {
        if (!activarAlEntrarEnZona) return;

        if (other.CompareTag(tagJugador))
            Cambiar();
    }

    public void Cambiar()
    {
        recolocarTrasCarga = true;
        SceneManager.LoadScene(nombreEscena);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Registrar()
    {
        recolocarTrasCarga = false;
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (!recolocarTrasCarga) return;
        recolocarTrasCarga = false;

        var rig = Object.FindFirstObjectByType<OVRCameraRig>();
        if (rig == null) return;

        // Helper temporal en la escena nueva para poder esperar a que el tracking se actualice.
        var helper = new GameObject("RecolocarJugador").AddComponent<RecolocarJugador>();
        helper.Iniciar(rig);
    }

    // El tracking del casco es relativo al origen físico del Guardian (Floor Level), así que
    // la distancia que el jugador ha caminado en la sala anterior se mantiene en la nueva y
    // aparece desplazado respecto al Camera Rig. Aquí se mueve el rig para que la cabeza
    // quede justo donde estaba colocado el Camera Rig en la escena, mirando hacia su frente.
    private class RecolocarJugador : MonoBehaviour
    {
        private OVRCameraRig rig;

        public void Iniciar(OVRCameraRig rigObjetivo)
        {
            rig = rigObjetivo;
            StartCoroutine(Recolocar());
        }

        private IEnumerator Recolocar()
        {
            Vector3 puntoSpawn = rig.transform.position;
            Vector3 frenteSpawn = Vector3.ProjectOnPlane(rig.transform.forward, Vector3.up);

            // Esperar a que el rig haya leído la pose real del casco.
            yield return null;
            yield return new WaitForEndOfFrame();

            if (rig != null && rig.centerEyeAnchor != null)
            {
                Transform rigT = rig.transform;
                Transform cabeza = rig.centerEyeAnchor;

                // 1) Girar el rig alrededor de la cabeza para que el jugador mire al frente del spawn.
                Vector3 frenteCabeza = Vector3.ProjectOnPlane(cabeza.forward, Vector3.up);
                if (frenteCabeza.sqrMagnitude > 0.0001f && frenteSpawn.sqrMagnitude > 0.0001f)
                {
                    float giro = Vector3.SignedAngle(frenteCabeza, frenteSpawn, Vector3.up);
                    rigT.RotateAround(cabeza.position, Vector3.up, giro);
                }

                // 2) Desplazar el rig en horizontal para que la cabeza quede sobre el punto de spawn.
                Vector3 desfase = puntoSpawn - cabeza.position;
                desfase.y = 0f;
                rigT.position += desfase;

                Physics.SyncTransforms();
            }

            Destroy(gameObject);
        }
    }
}
