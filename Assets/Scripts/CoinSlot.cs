using UnityEngine;

public class CoinSlot : MonoBehaviour
{
    [SerializeField] SlotMachine machine;      // la máquina a la que pertenece esta ranura
    [SerializeField] string coinTag = "Coin";
    [SerializeField] bool destroyCoin = true;

    void OnTriggerEnter(Collider other)
    {
        // El collider puede estar en un hijo de la moneda, por eso se mira también el padre
        Transform coin = other.attachedRigidbody != null ? other.attachedRigidbody.transform : other.transform;
        if (!coin.CompareTag(coinTag)) return;

        machine.InsertCoin();
        Debug.Log("Moneda insertada en " + machine.name);

        if (destroyCoin) Destroy(coin.gameObject);
        else coin.gameObject.SetActive(false);
    }
}