using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] Transform hinge;
    [SerializeField] float openAngle = 90f;
    [SerializeField] float duration = 1.5f;

    bool _open;

    public void Open()
    {
        if (_open) return;
        _open = true;
        StartCoroutine(OpenRoutine());
    }

    IEnumerator OpenRoutine()
    {
        Quaternion from = hinge.localRotation;
        Quaternion to = from * Quaternion.Euler(0f, openAngle, 0f);
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            hinge.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0f, 1f, t / duration));
            yield return null;
        }
        hinge.localRotation = to;
    }
}