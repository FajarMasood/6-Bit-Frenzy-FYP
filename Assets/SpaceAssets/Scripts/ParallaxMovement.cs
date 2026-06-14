using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxMovement : MonoBehaviour
{
    [Tooltip("The speed multiplier for the parallax effect. Lower values mean slower movement (further background).")]
    [Range(0f, 1f)]
    public float parallaxFactor = 0.5f;

    private Transform cameraTransform;
    private Vector3 previousCameraPosition;

    void Start()
    {
        cameraTransform = Camera.main.transform;
        previousCameraPosition = cameraTransform.position;
    }

    void LateUpdate()
    {
        float deltaX = cameraTransform.position.x - previousCameraPosition.x;
        Vector3 currentPosition = transform.position;
        currentPosition.x += deltaX * parallaxFactor;
        transform.position = currentPosition;

        previousCameraPosition = cameraTransform.position;
    }
}