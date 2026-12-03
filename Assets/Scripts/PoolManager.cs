
using UnityEngine;
using UnityEngine.Events;

public class PoolManager : MonoBehaviour
{
    [SerializeField] GameObject ballsPrefab;
    [SerializeField] Transform spawnPoint;
    [SerializeField] string[] sequence;
    [SerializeField] UnityEvent onWin;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip contraseña;

    [Header("Debug")]
    [SerializeField] bool coinInserted;

    GameObject _currentBalls;
    int _index;
    bool _playing, _completed;

    void OnValidate()
    {
        if (!Application.isPlaying) return;

        if (coinInserted && !_playing) InsertCoin();
        else if (!coinInserted && _playing) StopGame();
    }

    public void InsertCoin()
    {
        if (_playing || _completed)
        {
            coinInserted = _playing;
            return;
        }

        ClearBalls();
        _currentBalls = Instantiate(ballsPrefab, spawnPoint.position, spawnPoint.rotation);
        _index = 0;
        _playing = true;
        coinInserted = true;
    }

    public void BallPocketed(string ballName)
    {
        if (!_playing) return;

        if (ballName == sequence[_index])
        {
            if (++_index >= sequence.Length)
            {
                _completed = true;
                StopGame(destroyBalls: false);

                if (audioSource != null && contraseña != null)
                {
                    audioSource.PlayOneShot(contraseña);
                }

                onWin.Invoke();
            }
        }
        else
        {
            StopGame();
        }
    }

    void StopGame(bool destroyBalls = true)
    {
        _playing = false;
        coinInserted = false;
        if (destroyBalls) ClearBalls();
    }

    void ClearBalls()
    {
        if (_currentBalls != null) Destroy(_currentBalls);
    }
}
