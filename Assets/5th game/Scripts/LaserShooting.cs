using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserShooting : MonoBehaviour
{
    float speed;
    // Start is called before the first frame update
    void Start()
    {
        speed = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 position = transform.position;

        // Corrected movement: Add to the current position
        position.y += speed * Time.deltaTime; // This is the fix!

        transform.position = position;

        Vector2 max = Camera.main.ViewportToWorldPoint( new Vector2(1,1));

        if(transform.position.y > max.y)
        {
            Destroy(gameObject);
        }
    }


     void OnTriggerEnter2D(Collider2D col)
    {
        if(col.tag == "Enemyship") 
        {
            Destroy(gameObject);
        }
    }
}