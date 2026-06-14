using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserController : MonoBehaviour
{
    public float laserSpeed = 25f;

    void Update()
    {
        transform.Translate(Vector3.up * laserSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Laser collided with: " + collision.gameObject.name);

        if (collision.gameObject.tag == "Enemy")
        {
            Debug.Log("Laser hit an enemy!");
            Destroy(collision.gameObject); // Destroy the enemy immediately
            StartCoroutine(DestroyLaserDelayed()); // Destroy the laser with a small delay
        }
    }

    IEnumerator DestroyLaserDelayed()
    {
        yield return null; // Wait for the end of the current frame
        Destroy(this.gameObject);
    }
}