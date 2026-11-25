using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SlotMachine : MonoBehaviour
{
    [SerializeField] SlotReel[] reels;               // los 3 rodillos
    [SerializeField] float spinBeforeFirstStop = 1.5f;
    [SerializeField] float delayBetweenStops = 0.4f;

    [Header("Moneda")]
    [SerializeField] bool requireCoin = false;       // false = modo debug, juega sin moneda

    [Header("Debug")]
    [SerializeField] int[] debugForcedFaces;         // vacío = aleatorio; si no, 3 valores 0..14

    public UnityEvent onSpinStarted;
    public UnityEvent onSpinFinished;                // en la máquina "indicada", conecta aquí Door.Open

    int _credits;
    bool _isSpinning;

    public void InsertCoin() => _credits++;

    // Conecta esto al On Pulled del LeverTrigger
    public void Pull()
    {
        if (_isSpinning) return;
        if (requireCoin)
        {
            if (_credits <= 0) return;
            _credits--;
        }
        StartCoroutine(PlayRoutine());
    }

    IEnumerator PlayRoutine()
    {
        _isSpinning = true;
        onSpinStarted.Invoke();

        foreach (var r in reels) r.StartSpin();
        yield return new WaitForSeconds(spinBeforeFirstStop);

        for (int i = 0; i < reels.Length; i++)
        {
            int face = (debugForcedFaces != null && debugForcedFaces.Length > i)
                ? debugForcedFaces[i]
                : Random.Range(0, SlotReel.FaceCount);

            yield return reels[i].StopOnFace(face);    // los demás siguen girando
            yield return new WaitForSeconds(delayBetweenStops);
        }

        _isSpinning = false;
        onSpinFinished.Invoke();
    }
}