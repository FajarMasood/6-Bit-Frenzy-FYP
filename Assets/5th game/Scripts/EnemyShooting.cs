using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public GameObject EnemyLaserPrefab; 

    public float FireRate = 1f; 
    public float InitialFireDelay = 1f; 

    private GameObject playerShip;

    void Awake()
    {
        playerShip = GameObject.Find("PlayerGo");
        if (playerShip == null)
        {
            Debug.LogError("EnemyShooting: PlayerGo not found in scene!");
        }
    }

    void Start()
    {
        InvokeRepeating("FireLaser", InitialFireDelay, FireRate);
    }

    void FireLaser()
    {
        if (playerShip != null)
        {
            GameObject newLaser = Instantiate(EnemyLaserPrefab);
            newLaser.transform.position = transform.position;

            Vector2 directionToPlayer = (playerShip.transform.position - newLaser.transform.position).normalized;
            
            EnemyLaser laserScript = newLaser.GetComponent<EnemyLaser>();
            if (laserScript != null)
            {
                laserScript.SetDirection(directionToPlayer);
            }
            else
            {
                Debug.LogError("EnemyShooting: EnemyLaser script missing on EnemyLaserPrefab!");
            }
        }
        else
        {
            CancelInvoke("FireLaser");
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag == "Playership") 
        {
            Destroy(gameObject);
        }
    }
}