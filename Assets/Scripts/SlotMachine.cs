
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SlotMachine : MonoBehaviour
{
    [SerializeField] SlotReel[] reels;
    [SerializeField] float spinBeforeFirstStop = 1.5f;
    [SerializeField] float delayBetweenStops = 0.4f;

    [Header("Moneda")]
    [SerializeField] bool requireCoin = false;

    [Header("Debug")]
    [SerializeField] int[] debugForcedFaces;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip slotwin;

    public UnityEvent onSpinStarted;
    public UnityEvent onSpinFinished;

    int _credits;
    bool _isSpinning;

    public void InsertCoin() => _credits++;

    public void Pull()
    {
        if (_isSpinning) return;

        if (requireCoin)
        {
            if (_credits <= 0) return;
            _credits--;
        }

        // Reproducir sonido al bajar la palanca
        if (audioSource != null && slotwin != null)
        {
            audioSource.PlayOneShot(slotwin);
        }

        StartCoroutine(PlayRoutine());
    }

    IEnumerator PlayRoutine()
    {
        _isSpinning = true;
        onSpinStarted.Invoke();

        foreach (var r in reels)
            r.StartSpin();

        yield return new WaitForSeconds(spinBeforeFirstStop);

        for (int i = 0; i < reels.Length; i++)
        {
            int face = (debugForcedFaces != null && debugForcedFaces.Length > i)
                ? debugForcedFaces[i]
                : Random.Range(0, SlotReel.FaceCount);

            yield return reels[i].StopOnFace(face);
            yield return new WaitForSeconds(delayBetweenStops);
        }

        _isSpinning = false;
        onSpinFinished.Invoke();
    }
}
