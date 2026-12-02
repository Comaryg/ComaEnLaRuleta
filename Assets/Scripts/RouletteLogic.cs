using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class RouletteLogic : MonoBehaviour
{
    [Header("Sucesión")]
    [Tooltip("Números que irá marcando la ruleta, en orden. Solo se usan los primeros 'maxNumbers'.")]
    [SerializeField] List<int> sequence = new List<int> { 7, 14, 21, 28 };
    [SerializeField] int maxNumbers = 4;

    [Header("Casillas de la ruleta")]
    [Tooltip("Centro de la rueda (y padre de las bolas colocadas: si la rueda gira, las bolas giran con ella). Vacío = este objeto.")]
    [SerializeField] Transform wheelCenter;
    [Tooltip("Eje de la rueda en local (normalmente Y).")]
    [SerializeField] Vector3 wheelAxis = Vector3.up;
    [SerializeField] float pocketRadius = 0.3f;
    [SerializeField] float pocketHeight = 0.02f;
    [Tooltip("Gira todas las casillas para que el 0 caiga donde está el 0 del modelo.")]
    [SerializeField] float angleOffset = 0f;
    [Tooltip("Marca si los números del modelo van en sentido horario visto desde arriba.")]
    [SerializeField] bool clockwise = true;
    [Tooltip("Orden de los números alrededor de la rueda (por defecto, ruleta europea).")]
    [SerializeField] int[] wheelOrder =
    {
        0, 32, 15, 19, 4, 21, 2, 25, 17, 34, 6, 27, 13, 36, 11, 30, 8, 23, 10,
        5, 24, 16, 33, 1, 20, 14, 31, 9, 22, 18, 29, 7, 28, 12, 35, 3, 26
    };
    [Tooltip("Opcional: casillas puestas a mano. Índice = número (0..36). Si una existe, se usa en vez del cálculo.")]
    [SerializeField] Transform[] manualPockets;

    [Header("Animación de la bola")]
    [SerializeField] float moveTime = 0.8f;
    [SerializeField] float arcHeight = 0.15f;
    [Tooltip("Tamaño final de la bola respecto a su tamaño original (0.5 = la mitad).")]
    [SerializeField, Range(0.05f, 1f)] float placedScale = 0.5f;

    [Header("Salida (opcional)")]
    [SerializeField] TMP_Text numberText;

    public UnityEvent<int> onNumberShown;   // por si quieres enganchar sonido/animación
    public UnityEvent onSequenceFinished;   // se lanza al marcar el último número

    int _index;

    Transform Center => wheelCenter != null ? wheelCenter : transform;
    int Limit => Mathf.Min(maxNumbers, sequence.Count);

    // Código completo para el keypad: los números de la sucesión concatenados (p.ej. 7,14,21,28 -> "7142128")
    public string Code => string.Concat(sequence.GetRange(0, Limit));

    // Conecta esto al "On Coin Object Inserted" del CoinSlot (con Keep Coin activado):
    // la bola se coloca en la casilla del siguiente número y se queda fija.
    public void OnBallInserted(GameObject ball)
    {
        if (_index >= Limit)
        {
            Freeze(ball);              // ya no quedan números: la dejamos quieta donde está
            return;
        }

        int number = NextNumber();
        Freeze(ball);
        StartCoroutine(MoveToPocket(ball.transform, number));
    }

    // Versión sin bola (solo texto/evento). Úsala con "On Coin Inserted" si no quieres colocar bolas.
    public void OnCoinInserted()
    {
        if (_index >= Limit) return;
        NextNumber();
    }

    public void ResetSequence()
    {
        _index = 0;
        if (numberText != null) numberText.text = "";
    }

    int NextNumber()
    {
        int number = sequence[_index];
        _index++;

        if (numberText != null) numberText.text = number.ToString();
        Debug.Log($"[RouletteLogic] Número {_index}/{Limit}: {number}");
        onNumberShown.Invoke(number);
        if (_index >= Limit) onSequenceFinished.Invoke();
        return number;
    }

    // Deja la bola sin física ni interacción: ya no se puede coger ni mover.
    void Freeze(GameObject ball)
    {
        ball.tag = "Untagged";   // que el CoinSlot no la vuelva a contar

        foreach (var rb in ball.GetComponentsInChildren<Rigidbody>())
        {
            if (!rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        foreach (var col in ball.GetComponentsInChildren<Collider>()) col.enabled = false;

        // Desactiva los componentes de interacción de Meta (Grabbable, GrabInteractable, etc.).
        // Al desactivarlos, si la mano la tenía cogida, la suelta.
        foreach (var mb in ball.GetComponentsInChildren<MonoBehaviour>(true))
        {
            string ns = mb.GetType().Namespace;
            if (ns != null && ns.StartsWith("Oculus.Interaction")) mb.enabled = false;
        }
    }

    IEnumerator MoveToPocket(Transform ball, int number)
    {
        yield return null;   // un frame para que el SDK suelte la bola si estaba cogida

        ball.SetParent(Center, true);
        Vector3 startLocal = ball.localPosition;
        Vector3 endLocal = PocketLocalPosition(number);
        Vector3 up = wheelAxis.normalized;
        Vector3 startScale = ball.localScale;
        Vector3 endScale = startScale * placedScale;

        for (float t = 0; t < moveTime; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0, 1, t / moveTime);
            ball.localPosition = Vector3.Lerp(startLocal, endLocal, k) + up * (Mathf.Sin(k * Mathf.PI) * arcHeight);
            ball.localScale = Vector3.Lerp(startScale, endScale, k);
            yield return null;
        }
        ball.localPosition = endLocal;
        ball.localScale = endScale;
    }

    // Posición de la casilla en el espacio local del centro de la rueda
    Vector3 PocketLocalPosition(int number)
    {
        if (manualPockets != null && number >= 0 && number < manualPockets.Length && manualPockets[number] != null)
            return Center.InverseTransformPoint(manualPockets[number].position);

        int slot = System.Array.IndexOf(wheelOrder, number);
        if (slot < 0) slot = 0;

        Vector3 axis = wheelAxis.normalized;
        Vector3 reference = Vector3.Cross(axis, Mathf.Abs(axis.z) < 0.9f ? Vector3.forward : Vector3.right).normalized;
        float angle = angleOffset + (clockwise ? 1 : -1) * slot * 360f / wheelOrder.Length;
        Vector3 dir = Quaternion.AngleAxis(angle, axis) * reference;
        return dir * pocketRadius + axis * pocketHeight;
    }

#if UNITY_EDITOR
    // Dibuja las casillas en la vista Scene para ajustar radio/offset sobre el modelo
    void OnDrawGizmosSelected()
    {
        if (wheelOrder == null || wheelOrder.Length == 0) return;
        for (int i = 0; i < wheelOrder.Length; i++)
        {
            int n = wheelOrder[i];
            Vector3 p = Center.TransformPoint(PocketLocalPosition(n));
            bool used = sequence.GetRange(0, Limit).Contains(n);
            Gizmos.color = n == 0 ? Color.green : used ? Color.yellow : Color.white;
            Gizmos.DrawWireSphere(p, used ? 0.012f : 0.008f);
            UnityEditor.Handles.Label(p, n.ToString());
        }
    }
#endif
}
