using System.Collections;
using UnityEngine;

// Botón de un Keypad. Se pulsa de dos formas:
//  - Por contacto: cualquier collider (dedo, mando...) que entre en su trigger.
//  - Por código/evento: llamando a Press() (p.ej. desde un PokeInteractable de Meta).
[RequireComponent(typeof(Collider))]
public class KeypadButton : MonoBehaviour
{
    public enum KeyType { Digit, Delete, Clear, Submit }

    [SerializeField] Keypad keypad;
    [SerializeField] KeyType type = KeyType.Digit;
    [SerializeField, Range(0, 9)] int digit;

    [Header("Contacto")]
    [Tooltip("Vacío = cualquier collider pulsa el botón. Si pones un tag, solo los objetos con ese tag.")]
    [SerializeField] string pressTag = "";
    [SerializeField] float cooldown = 0.3f;

    [Header("Animación")]
    [SerializeField] Transform visual;          // la parte que se hunde (por defecto, este objeto)
    [SerializeField] float pressDepth = 0.008f; // hacia +Z local (hacia dentro del keypad)
    [SerializeField] float pressTime = 0.08f;

    float _lastPress = -999f;
    Vector3 _restPos;

    public void Setup(Keypad pad, KeyType keyType, int keyDigit)
    {
        keypad = pad;
        type = keyType;
        digit = keyDigit;
    }

    void Awake()
    {
        if (visual == null) visual = transform;
        _restPos = visual.localPosition;
    }

    void OnTriggerEnter(Collider other)
    {
        if (keypad != null && other.transform.IsChildOf(keypad.transform)) return; // ignora el propio keypad
        if (!string.IsNullOrEmpty(pressTag) && !other.CompareTag(pressTag)) return;
        Press();
    }

    public void Press()
    {
        if (keypad == null || Time.time - _lastPress < cooldown) return;
        _lastPress = Time.time;

        switch (type)
        {
            case KeyType.Digit:  keypad.PressDigit(digit); break;
            case KeyType.Delete: keypad.Delete(); break;
            case KeyType.Clear:  keypad.Clear(); break;
            case KeyType.Submit: keypad.Submit(); break;
        }

        StopAllCoroutines();
        StartCoroutine(PressAnim());
    }

    IEnumerator PressAnim()
    {
        Vector3 down = _restPos + Vector3.forward * pressDepth;
        for (float t = 0; t < pressTime; t += Time.deltaTime)
        {
            visual.localPosition = Vector3.Lerp(_restPos, down, t / pressTime);
            yield return null;
        }
        for (float t = 0; t < pressTime; t += Time.deltaTime)
        {
            visual.localPosition = Vector3.Lerp(down, _restPos, t / pressTime);
            yield return null;
        }
        visual.localPosition = _restPos;
    }
}
