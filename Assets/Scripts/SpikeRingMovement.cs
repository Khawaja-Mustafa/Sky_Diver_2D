using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeRingMovement : MonoBehaviour
{
    public float speed = 2f; // Speed of movement
    //private float leftBoundary; // The left boundary for the spike ring
    public GameManager gmmngr;

    private void Start()
    {
        gmmngr = FindObjectOfType<GameManager>();
        // Set the left boundary, you can adjust this as needed
        //leftBoundary = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, Camera.main.transform.position.z)).x - 1f; // Adjust -1f as needed
    }

    private void Update()
    {
        // Move the spike ring left
        transform.position += Vector3.left * gmmngr.obstacle_2_speed * Time.deltaTime;
        transform.position += Vector3.up * gmmngr.Obstacle_2_upward_speed * Time.deltaTime;

        //// Check if the spike ring has moved past the left boundary
        //if (transform.position.x < leftBoundary)
        //{
        //    Destroy(gameObject); // Destroy or deactivate the object
        //}
    }
}
