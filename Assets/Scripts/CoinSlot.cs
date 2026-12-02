using UnityEngine;
using UnityEngine.Events;

public class CoinSlot : MonoBehaviour
{
    [SerializeField] string coinTag = "Coin";
    [SerializeField] bool destroyCoin = true;
    [Tooltip("Si está activo, la moneda no se destruye ni se oculta (la gestiona quien escuche On Coin Object Inserted).")]
    [SerializeField] bool keepCoin = false;
    [SerializeField] UnityEvent onCoinInserted;
    [SerializeField] UnityEvent<GameObject> onCoinObjectInserted;   // igual que el anterior, pero pasa la moneda

    void OnTriggerEnter(Collider other)
    {
        Transform coin = other.attachedRigidbody != null ? other.attachedRigidbody.transform : other.transform;
        if (!coin.CompareTag(coinTag)) return;

        onCoinInserted.Invoke();
        onCoinObjectInserted.Invoke(coin.gameObject);

        if (keepCoin) return;
        if (destroyCoin) Destroy(coin.gameObject);
        else coin.gameObject.SetActive(false);
    }
}
