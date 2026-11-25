using UnityEngine;
using UnityEngine.Events;

public class LeverTrigger : MonoBehaviour
{
    [SerializeField] LeverTransformer lever;
    [SerializeField] float fullAngle = 45f;                       // tu Max Angle, en valor absoluto
    [SerializeField, Range(0f, 1f)] float pullThreshold = 0.9f;   // cuánto hay que bajarla para activar
    [SerializeField, Range(0f, 1f)] float rearmThreshold = 0.2f;  // cuánto debe volver para activarse otra vez

    public UnityEvent onPulled;

    bool armed = true;

    void Update()
    {
        float pull = Mathf.Abs(lever.Angle) / fullAngle;   // 0 = reposo, 1 = abajo del todo

        if (armed && pull >= pullThreshold)
        {
            armed = false;
            onPulled.Invoke();
        }
        else if (!armed && pull <= rearmThreshold)
        {
            armed = true;
        }
    }
}