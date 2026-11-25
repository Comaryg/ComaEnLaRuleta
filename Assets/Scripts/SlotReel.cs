using System.Collections;
using UnityEngine;

public class SlotReel : MonoBehaviour
{
    public const int FaceCount = 16;
    const float FaceAngle = 360f / FaceCount;   // 24°

    [SerializeField] Vector3 axis = Vector3.right;   // eje de giro (local)
    [SerializeField] float faceOffset = 0f;          // ángulo para alinear la cara 0 con la ventana
    [SerializeField] float spinSpeed = 720f;         // grados/segundo
    [SerializeField] float stopDuration = 1f;        // duración mínima del frenado

    Quaternion _rest;
    float _angle;
    bool _spinning;

    public int CurrentFace { get; private set; }

    void Awake() => _rest = transform.localRotation;

    void Update()
    {
        if (!_spinning) return;
        _angle += spinSpeed * Time.deltaTime;
        Apply();
    }

    public void StartSpin() => _spinning = true;

    public IEnumerator StopOnFace(int face)
    {
        _spinning = false;
        _angle = Mathf.Repeat(_angle, 360f);

        float v = spinSpeed;
        float target = face * FaceAngle + faceOffset;
        float dist = Mathf.Repeat(target - _angle, 360f);

        // Asegura recorrido suficiente para frenar sin tirón
        float minDist = v * stopDuration * 0.5f;
        while (dist < minDist) dist += 360f;

        // Deceleración lineal: empieza a velocidad v y acaba en 0 justo en la cara
        float duration = 2f * dist / v;
        float start = _angle;

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            _angle = start + v * t - (v / (2f * duration)) * t * t;
            Apply();
            yield return null;
        }

        _angle = start + dist;
        Apply();
        CurrentFace = face;
    }

    void Apply() =>
        transform.localRotation = _rest * Quaternion.AngleAxis(_angle, axis.normalized);
}