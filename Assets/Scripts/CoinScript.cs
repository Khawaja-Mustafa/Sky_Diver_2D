using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinScript : MonoBehaviour
{
    public float speed = 2f; // Speed of movement
    public GameManager gmmngr;

    private void Start()
    {
        gmmngr = FindObjectOfType<GameManager>();
    }

    private void Update()
    {
        transform.position += Vector3.up * gmmngr.Coin_Speed_upward * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Increments the count of coins collected during gameplay
            gmmngr.coins_Collected++;
            Debug.Log("Coins: " + gmmngr.coins_Collected);
            // UI Text for collected coins
            gmmngr.Coins_Collected_Text.text = gmmngr.coins_Collected.ToString();

            // Destroy the coin after a brief delay to allow the sound to play
            Destroy(gameObject);
        }
    }
}
