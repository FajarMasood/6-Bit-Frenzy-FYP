using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmokeHandler : MonoBehaviour
{
    float ParticleEmissionRate = 0;
    CarController carcontroller;
    ParticleSystem particlesystemSmoke;
    ParticleSystem.EmissionModule particlesystemEmissionModule;

    // Use Awake to initialize things before the Start method
    void Awake()
    {
        carcontroller = GetComponentInParent<CarController>(); // Ensures you're accessing the parent carcontroller
        particlesystemSmoke = GetComponent<ParticleSystem>(); // Access the ParticleSystem on the same GameObject
        
        if (particlesystemSmoke != null)
        {
            particlesystemEmissionModule = particlesystemSmoke.emission; // Access the emission module
            particlesystemEmissionModule.rateOverTime = 0; // Initialize to 0 initially
        }
        else
        {
            Debug.LogError("ParticleSystem is missing on the GameObject.");
        }

        if (carcontroller == null)
        {
            Debug.LogError("CarController is missing on the parent GameObject.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Check if rateOverTime is greater than 0 using the constantMin value (since it's a MinMaxCurve)
        if (particlesystemEmissionModule.rateOverTime.constantMin >= 0)
        {
            // Smoothly lerp the particle emission rate towards zero
            ParticleEmissionRate = Mathf.Lerp(ParticleEmissionRate, 0, Time.deltaTime * 5);
            particlesystemEmissionModule.rateOverTime = ParticleEmissionRate;

            if (carcontroller.isTireScreeching(out float lateralVelocity, out bool isBraking))
            {
                if (isBraking)
                {
                    ParticleEmissionRate = 30; // Brake = high smoke
                }
                else
                {
                    ParticleEmissionRate = Mathf.Abs(lateralVelocity) * 2; // Adjust smoke based on lateral velocity
                }
            }
        }
    }
}
