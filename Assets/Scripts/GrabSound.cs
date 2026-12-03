
using UnityEngine;

public class GrabSound : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip sonidoCoger;

    public void PlayGrabSound()
    {
        if (audioSource != null && sonidoCoger != null)
        {
            audioSource.PlayOneShot(sonidoCoger);
        }
    }
}
