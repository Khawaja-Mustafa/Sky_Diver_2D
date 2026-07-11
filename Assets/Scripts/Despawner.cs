using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Despawner : MonoBehaviour
{
    public string obstacleTag = "Obstacle"; // Tag of the obstacles to be destroyed

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Despawner Collided with: " + other.gameObject.name);
        if (other.CompareTag(obstacleTag))
        {
            Destroy(other.gameObject);
        }
    }
}
