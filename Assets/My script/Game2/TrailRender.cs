using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrailRender : MonoBehaviour
{    CarController topDownCarController;
    TrailRenderer trailRenderer;

    void Awake()
    {
        topDownCarController = GetComponentInParent<CarController>(); // Corrected typo and capitalization
        trailRenderer = GetComponent<TrailRenderer>();
        trailRenderer.emitting = false;
    }

    void Update()
    {
        if (topDownCarController == null) // Check if the component is found
        {
            Debug.LogError("CarController not found in parent!");
            return; // Exit early to avoid errors
        }

        if (topDownCarController.isTireScreeching(out float lateralVelocity, out bool isBraking))
        {
            trailRenderer.emitting = true;
        }
        else
        {
            trailRenderer.emitting = false; // Corrected: Setting emitting to false
        }
    }

 
}

