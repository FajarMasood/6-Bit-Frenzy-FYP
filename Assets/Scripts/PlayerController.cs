using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;

    [Header("Laser")]
    public GameObject Laser;
    public Transform laserSpawnPosition;
    public float destroyTime = 5f; // Set a default destroyTime here, adjust in Inspector

    private void Update()
    {
        PlayerMovement();
        PlayerShoot();
    }

    void PlayerMovement()
    {
        float xPos = Input.GetAxis("Horizontal");
        float yPos = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3 (xPos,yPos,0)* speed * Time.deltaTime;
        transform.Translate (movement);
    }

    void PlayerShoot()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            // Instantiate the laser at the spawn position with its original rotation.
            GameObject gm = Instantiate(Laser, laserSpawnPosition.position, Quaternion.identity);
            gm.transform.SetParent(null);
            Destroy (gm, destroyTime);
        }
    }
}