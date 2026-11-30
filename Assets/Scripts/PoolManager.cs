using UnityEngine;
using UnityEngine.Events;

public class PoolManager : MonoBehaviour
{
    [SerializeField] GameObject ballsPrefab;
    [SerializeField] Transform spawnPoint;
    [SerializeField] string[] sequence;
    [SerializeField] UnityEvent onWin;

    [Header("Debug")]
    [SerializeField] bool coinInserted;   // true = moneda dentro / partida activa

    GameObject _currentBalls;
    int _index;
    bool _playing, _completed;

    // Se ejecuta cuando cambias algo en el Inspector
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
            coinInserted = _playing;   // mantiene el bool coherente si no se pudo iniciar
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
                StopGame(destroyBalls: false);   // deja las bolas, solo termina la partida
                onWin.Invoke();
            }
        }
        else
        {
            StopGame();   // fallo: se quitan las bolas y hace falta otra moneda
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