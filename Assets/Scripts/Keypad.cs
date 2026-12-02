using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Keypad : MonoBehaviour
{
    [Header("Código")]
    [Tooltip("Si está asignada, el código correcto se toma de la ruleta (su sucesión concatenada).")]
    [SerializeField] RouletteLogic roulette;
    [Tooltip("Solo se usa si no hay ruleta asignada.")]
    [SerializeField] string fallbackCode = "1234";
    [Tooltip("Comprueba el código automáticamente al llegar a su longitud (sin pulsar OK).")]
    [SerializeField] bool autoSubmit = true;

    [Header("Pantalla")]
    [SerializeField] TMP_Text display;
    [SerializeField] Color normalColor = Color.white;
    [SerializeField] Color correctColor = Color.green;
    [SerializeField] Color wrongColor = Color.red;
    [SerializeField] float wrongFeedbackTime = 1f;

    public UnityEvent onCorrect;   // conecta aquí Door.Open
    public UnityEvent onWrong;

    string _input = "";
    bool _unlocked;
    bool _busy;

    string Code => roulette != null ? roulette.Code : fallbackCode;

    void Start() => Refresh();

    // Botones 0-9: en el evento del botón, llama a PressDigit con el número como parámetro
    public void PressDigit(int digit)
    {
        if (_unlocked || _busy) return;
        if (_input.Length >= Code.Length) return;

        _input += Mathf.Clamp(digit, 0, 9).ToString();
        Refresh();

        if (autoSubmit && _input.Length == Code.Length) Submit();
    }

    public void Delete()
    {
        if (_unlocked || _busy || _input.Length == 0) return;
        _input = _input.Substring(0, _input.Length - 1);
        Refresh();
    }

    public void Clear()
    {
        if (_unlocked || _busy) return;
        _input = "";
        Refresh();
    }

    public void Submit()
    {
        if (_unlocked || _busy) return;

        if (_input == Code)
        {
            _unlocked = true;
            SetDisplay("OK", correctColor);
            onCorrect.Invoke();
        }
        else
        {
            onWrong.Invoke();
            StartCoroutine(WrongRoutine());
        }
    }

    IEnumerator WrongRoutine()
    {
        _busy = true;
        SetDisplay("ERROR", wrongColor);
        yield return new WaitForSeconds(wrongFeedbackTime);
        _input = "";
        _busy = false;
        Refresh();
    }

    void Refresh() => SetDisplay(_input, normalColor);

    void SetDisplay(string text, Color color)
    {
        if (display == null) return;
        display.text = text;
        display.color = color;
    }
}
