using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioHandler : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource tirescreeching;
    public AudioSource carEngine;
    public AudioSource carHit;

    float desiredEnginePitch = 0.5f;
    float tireScreechPitch = 0.5f;
    CarController carcontroller;

    void Awake()
    {
        carcontroller = GetComponentInParent<CarController>();
    }

    void Update()
    {
        if (carcontroller != null) // Null check added
        {
            UpdatEningSFX();
            UpdateTireScreeching();
        }
    }

    void UpdatEningSFX()
    {
        float velocityMagnitude = carcontroller.GetVelocityMagnitude();
        float desiredEngineVolume = velocityMagnitude * 0.05f;
        desiredEngineVolume = Mathf.Clamp(desiredEngineVolume, 0.2f, 1.0f);
        carEngine.volume = Mathf.Lerp(carEngine.volume, desiredEngineVolume, Time.deltaTime * 10);

        desiredEnginePitch = velocityMagnitude * 0.2f;
        desiredEnginePitch = Mathf.Clamp(desiredEnginePitch, 0.5f, 2f);
        carEngine.pitch = Mathf.Lerp(carEngine.pitch, desiredEnginePitch, Time.deltaTime * 1.5f);
    }

    void UpdateTireScreeching()
    {
        if (carcontroller.isTireScreeching(out float lateralVelocity, out bool isBraking))
        {
            if (isBraking)
            {
                tirescreeching.volume = Mathf.Lerp(tirescreeching.volume, 1.0f, Time.deltaTime * 10);
                tireScreechPitch = Mathf.Lerp(tireScreechPitch, 0.5f, Time.deltaTime * 10);
            }
            else
            {
                tirescreeching.volume = Mathf.Abs(lateralVelocity) * 0.05f;
                tireScreechPitch = Mathf.Abs(lateralVelocity) * 0.1f;
            }

            // Apply updated pitch
            tirescreeching.pitch = tireScreechPitch;
        }
        else
        {
            tirescreeching.volume = Mathf.Lerp(tirescreeching.volume, 0, Time.deltaTime * 10);
        }
    }

    // Fixed Unity collision callback name
    void OnCollisionEnter2D(Collision2D collision)
    {
        float relativeVelocity = collision.relativeVelocity.magnitude;
        float volume = relativeVelocity * 0.1f;

        carHit.pitch = Random.Range(0.95f, 1.05f); // small fix in range
        carHit.volume = volume;

        if (!carHit.isPlaying)
        {
            carHit.Play();
        }
    }
}
