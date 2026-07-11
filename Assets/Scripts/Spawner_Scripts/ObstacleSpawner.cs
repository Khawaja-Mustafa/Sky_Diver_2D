//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class ObstacleSpawner : MonoBehaviour
//{
//    public GameObject obstacle1Prefab; // The first prefab to spawn
//    public GameObject obstacle2Prefab; // The second prefab to spawn
//    public Vector3 spawnPosition1 = new Vector3(0, -10, 0); // Spawn position for obstacle 1
//    public Vector3[] spawnPositions2 = new Vector3[] // Possible spawn positions for obstacle 2
//    {
//        new Vector3(13, 0, 0),
//        new Vector3(13, 2, 0),
//        new Vector3(13, -2, 0),
//        new Vector3(13, 3, 0),
//        new Vector3(13, -3, 0)
//    };
//    public float spawnIntervalMin = 0.5f; // Minimum spawn interval
//    public float spawnIntervalMax = 2f; // Maximum spawn interval

//    private void Start()
//    {
//        // Start the spawning coroutine
//        StartCoroutine(SpawnObjects());
//    }

//    private IEnumerator SpawnObjects()
//    {
//        while (true)
//        {
//            // Spawn obstacle 1
//            if (CanSpawnAtPosition(spawnPosition1))
//            {
//                SpawnObject(obstacle1Prefab, spawnPosition1);
//            }

//            // Randomly select a spawn position for obstacle 2
//            Vector3 spawnPosition2 = spawnPositions2[Random.Range(0, spawnPositions2.Length)];
//            if (CanSpawnAtPosition(spawnPosition2))
//            {
//                SpawnObject(obstacle2Prefab, spawnPosition2);
//            }

//            // Wait for a random interval before the next spawn
//            float spawnInterval = Random.Range(spawnIntervalMin, spawnIntervalMax);
//            yield return new WaitForSeconds(spawnInterval);
//        }
//    }

//    private void SpawnObject(GameObject prefab, Vector3 position)
//    {
//        // Instantiate the prefab at the specified position with no rotation
//        Instantiate(prefab, position, Quaternion.identity);
//    }

//    private bool CanSpawnAtPosition(Vector3 position)
//    {
//        // Check if there are any obstacles in the vicinity
//        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, 1f); // Adjust the radius as needed
//        foreach (Collider2D collider in colliders)
//        {
//            if (collider.CompareTag("Obstacle") || collider.CompareTag("Obstacle_2")) // Ensure we only check for obstacles
//            {
//                return false; // Collision detected, cannot spawn here
//            }
//        }
//        return true; // Safe to spawn
//    }
//}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstacle1Prefab; // The first prefab to spawn
    public GameObject obstacle2Prefab; // The second prefab to spawn
    public GameObject coinPrefab; // The coin prefab to spawn
    public Vector3 spawnPosition1 = new Vector3(0, -10, 0); // Spawn position for obstacle 1
    public Vector3[] spawnPositions2 = new Vector3[] // Possible spawn positions for obstacle 2
    {
        new Vector3(13, 0, 0),
        new Vector3(13, 2, 0),
        new Vector3(13, -2, 0),
        new Vector3(13, 3, 0),
        new Vector3(13, -3, 0)
    };
    public float spawnIntervalMin = 0.5f; // Minimum spawn interval
    public float spawnIntervalMax = 2f; // Maximum spawn interval

    private int obstacleSpawnCount = 0; // Counter for spawned obstacles
    public int coinSpawnThreshold = 6; // Number of obstacles before a coin can spawn

    private void Start()
    {
        // Start the spawning coroutine
        StartCoroutine(SpawnObjects());
    }

    private IEnumerator SpawnObjects()
    {
        while (true)
        {
            // Spawn obstacle 1
            if (CanSpawnAtPosition(spawnPosition1))
            {
                SpawnObject(obstacle1Prefab, spawnPosition1);
                obstacleSpawnCount++; // Increment the counter
            }

            // Randomly select a spawn position for obstacle 2
            Vector3 spawnPosition2 = spawnPositions2[Random.Range(0, spawnPositions2.Length)];
            if (CanSpawnAtPosition(spawnPosition2))
            {
                SpawnObject(obstacle2Prefab, spawnPosition2);
                obstacleSpawnCount++; // Increment the counter
            }

            // Check if we can spawn a coin
            if (obstacleSpawnCount >= coinSpawnThreshold && CanSpawnAtPosition(spawnPosition1))
            {
                SpawnObject(coinPrefab, spawnPosition1);
                obstacleSpawnCount = 0; // Reset the counter after spawning a coin
            }

            // Wait for a random interval before the next spawn
            float spawnInterval = Random.Range(spawnIntervalMin, spawnIntervalMax);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnObject(GameObject prefab, Vector3 position)
    {
        // Instantiate the prefab at the specified position with no rotation
        Instantiate(prefab, position, Quaternion.identity);
    }

    private bool CanSpawnAtPosition(Vector3 position)
    {
        // Check if there are any obstacles in the vicinity
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, 1f); // Adjust the radius as needed
        foreach (Collider2D collider in colliders)
        {
            if (collider.CompareTag("Obstacle") || collider.CompareTag("Obstacle_2") || collider.CompareTag("Coin"))
            {
                return false; // Collision detected, cannot spawn here
            }
        }
        return true; // Safe to spawn
    }
}
