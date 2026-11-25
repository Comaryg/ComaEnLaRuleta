using Oculus.Interaction;
using UnityEngine;

public class LeverTransformer : MonoBehaviour, ITransformer
{
    [Header("Pivote")]
    [SerializeField] Transform pivot;                    // el objeto Lever
    [SerializeField] Vector3 localAxis = Vector3.right;  // eje de giro, en espacio local del pivote

    [Header("Límites (grados respecto al reposo)")]
    [SerializeField] float minAngle = 0f;
    [SerializeField] float maxAngle = 45f;               // si baja hacia el lado contrario, usa -45 y 0

    [Header("Retorno")]
    [SerializeField] bool returnToRest = true;
    [SerializeField] float returnSpeed = 6f;

    IGrabbable _grabbable;
    bool _initialized;
    bool _held;

    Vector3 _restPosInPivot;
    Quaternion _restRotInPivot;

    float _angle;          // ángulo actual respecto al reposo
    float _startAngle;     // ángulo al empezar el agarre
    Vector3 _startDir;     // dirección pivote→mano al empezar

    public float Angle => _angle;
    public float Normalized => Mathf.InverseLerp(minAngle, maxAngle, _angle);

    public void Initialize(IGrabbable grabbable)
    {
        _grabbable = grabbable;
        if (_initialized) return;
        _initialized = true;

        Transform t = _grabbable.Transform;
        _restPosInPivot = pivot.InverseTransformPoint(t.position);
        _restRotInPivot = Quaternion.Inverse(pivot.rotation) * t.rotation;
        _angle = 0f;
    }

    public void BeginTransform()
    {
        _held = true;
        _startAngle = _angle;
        _startDir = GetHandDirection();
    }

    public void UpdateTransform()
    {
        Vector3 dir = GetHandDirection();
        if (dir.sqrMagnitude < 1e-6f || _startDir.sqrMagnitude < 1e-6f) return;

        float delta = Vector3.SignedAngle(_startDir, dir, localAxis.normalized);
        _angle = Mathf.Clamp(_startAngle + delta, minAngle, maxAngle);
        Apply();
    }

    public void EndTransform()
    {
        _held = false;
    }

    void Update()
    {
        if (!_initialized || _held || !returnToRest) return;
        if (Mathf.Approximately(_angle, 0f)) return;

        _angle = Mathf.Lerp(_angle, 0f, 1f - Mathf.Exp(-returnSpeed * Time.deltaTime));
        if (Mathf.Abs(_angle) < 0.1f) _angle = 0f;
        Apply();
    }

    Vector3 GetHandDirection()
    {
        Vector3 handLocal = pivot.InverseTransformPoint(_grabbable.GrabPoints[0].position);
        return Vector3.ProjectOnPlane(handLocal, localAxis.normalized);
    }

    void Apply()
    {
        Quaternion q = Quaternion.AngleAxis(_angle, localAxis.normalized);
        Transform t = _grabbable.Transform;
        t.position = pivot.TransformPoint(q * _restPosInPivot);
        t.rotation = pivot.rotation * q * _restRotInPivot;
    }
}