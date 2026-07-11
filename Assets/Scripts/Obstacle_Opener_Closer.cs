using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle_Opener_Closer : MonoBehaviour
{
    public Transform leftObstacle;  // Reference to the left obstacle GameObject
    public Transform rightObstacle; // Reference to the right obstacle GameObject

    public GameManager gmmngr;
    // Positions
    public Vector3 leftOpenPosition = new Vector3(-14f, 0, 0); // Open position for left obstacle
    public Vector3 rightOpenPosition = new Vector3(14f, 0, 0); // Open position for right obstacle
    public Vector3 leftClosePosition = new Vector3(-4.45f, 0, 0);  // Close position for left obstacle
    public Vector3 rightClosePosition = new Vector3(4.45f, 0, 0);  // Close position for right obstacle

    public float speed = 10f; // Speed of opening/closing movement

    private bool movingTowardsClose = true; // State to track direction

    void Start()
    {
        gmmngr = FindObjectOfType<GameManager>();
        // Set the initial positions of the obstacles
        if (leftObstacle != null)
            leftObstacle.localPosition = leftOpenPosition;

        if (rightObstacle != null)
            rightObstacle.localPosition = rightOpenPosition;
    }

    void Update()
    {
        // Check if the obstacles are still valid before moving
        if (leftObstacle == null || rightObstacle == null)
        {
            // If either obstacle has been destroyed, exit the update
            return;
        }

        // Move the obstacles
        if (movingTowardsClose)
        {
            MoveObstacles(leftClosePosition, rightClosePosition);
            if (AreObstaclesAtTarget(leftClosePosition, rightClosePosition))
            {
                movingTowardsClose = false; // Change direction
            }
        }
        else
        {
            MoveObstacles(leftOpenPosition, rightOpenPosition);
            if (AreObstaclesAtTarget(leftOpenPosition, rightOpenPosition))
            {
                movingTowardsClose = true; // Change direction
            }
        }

        // Move the entire obstacle group upwards
        MoveUpwards();
    }

    private void MoveObstacles(Vector3 targetLeft, Vector3 targetRight)
    {
        // Move both obstacles towards their respective target positions
        leftObstacle.localPosition = Vector3.MoveTowards(leftObstacle.localPosition, targetLeft, speed * Time.deltaTime);
        rightObstacle.localPosition = Vector3.MoveTowards(rightObstacle.localPosition, targetRight, speed * Time.deltaTime);
    }

    private void MoveUpwards()
    {
        // Move the entire obstacle group upwards
        transform.localPosition += Vector3.up * gmmngr.obstacle_1_Speed * Time.deltaTime;
    }

    private bool AreObstaclesAtTarget(Vector3 targetLeft, Vector3 targetRight)
    {
        // Check if both obstacles have reached their target positions
        return Vector3.Distance(leftObstacle.localPosition, targetLeft) < 0.01f &&
               Vector3.Distance(rightObstacle.localPosition, targetRight) < 0.01f;
    }
}
