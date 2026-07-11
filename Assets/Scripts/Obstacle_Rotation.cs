using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle_Rotation : MonoBehaviour
{
    public float rotationSpeed = 50f; // Speed of rotation

    private void Update()
    {
        // Rotate the GameObject around its Z-axis
        transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
    }
}
