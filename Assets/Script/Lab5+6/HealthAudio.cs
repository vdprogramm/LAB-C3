using UnityEngine;

public class HealthAudio : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public AudioSource audioSource;

    void Start()
    {
        playerHealth.OnHealthChanged += PlaySound;
    }

    void PlaySound(int currentHealth)
    {
        audioSource.Play();
    }

    void OnDestroy()
    {
        playerHealth.OnHealthChanged -= PlaySound;
    }
}
