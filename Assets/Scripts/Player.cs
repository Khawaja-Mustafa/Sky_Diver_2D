using UnityEngine;
using UnityEngine.UI; // Include this if you're using UI elements

public class Player : MonoBehaviour
{
    public GameManager gameManager; // Reference to the GameManager
    private AudioSource coinAudioSource; // Reference to the AudioSource component
    private void Start()
    {
        coinAudioSource = GetComponent<AudioSource>(); // Get the AudioSource attached to the coin
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle") || other.CompareTag("Obstacle_2"))
        {
            GameOver();
        }
        if (other.CompareTag("Coin"))
        {
            // Play the coin collection sound
            if (coinAudioSource != null)
            {
                coinAudioSource.Play();
            }
        }
    }
    private void GameOver()
    {
        gameManager.GameOver();
        //// Destroy the player object
        ////Destroy(gameObject);
    }
}