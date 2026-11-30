using UnityEngine;
using UnityEngine.Events;

public class CoinSlot : MonoBehaviour
{
    [SerializeField] string coinTag = "Coin";
    [SerializeField] bool destroyCoin = true;
    [SerializeField] UnityEvent onCoinInserted;

    void OnTriggerEnter(Collider other)
    {
        Transform coin = other.attachedRigidbody != null ? other.attachedRigidbody.transform : other.transform;
        if (!coin.CompareTag(coinTag)) return;

        onCoinInserted.Invoke();

        if (destroyCoin) Destroy(coin.gameObject);
        else coin.gameObject.SetActive(false);
    }
}