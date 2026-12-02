using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class RouletteLogic : MonoBehaviour
{
    [Header("Sucesión")]
    [Tooltip("Números que irá diciendo la ruleta, en orden. Solo se usan los primeros 'maxNumbers'.")]
    [SerializeField] List<int> sequence = new List<int> { 7, 14, 21, 28 };
    [SerializeField] int maxNumbers = 4;

    [Header("Salida")]
    [Tooltip("Opcional: texto donde se muestra el número.")]
    [SerializeField] TMP_Text numberText;

    public UnityEvent<int> onNumberShown;   // por si quieres enganchar sonido/animación
    public UnityEvent onSequenceFinished;   // se lanza al decir el último número

    int _index;

    // Código completo para el keypad: los números de la sucesión concatenados (p.ej. 7,14,21,28 -> "7142128")
    public string Code
    {
        get
        {
            int limit = Mathf.Min(maxNumbers, sequence.Count);
            return string.Concat(sequence.GetRange(0, limit));
        }
    }

    // Conecta esto al On Coin Inserted del CoinSlot
    public void OnCoinInserted()
    {
        int limit = Mathf.Min(maxNumbers, sequence.Count);
        if (_index >= limit) return;   // ya se han dicho todos

        int number = sequence[_index];
        _index++;

        if (numberText != null) numberText.text = number.ToString();
        Debug.Log($"[RouletteLogic] Número {_index}/{limit}: {number}");
        onNumberShown.Invoke(number);

        if (_index >= limit) onSequenceFinished.Invoke();
    }

    public void ResetSequence()
    {
        _index = 0;
        if (numberText != null) numberText.text = "";
    }
}
