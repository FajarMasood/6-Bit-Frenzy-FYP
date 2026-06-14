using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moving : MonoBehaviour
{
    public Transform posA,posB;
    public int speed;
    Vector2 tragetPos;
    // Start is called before the first frame update
    void Start()
    {
        tragetPos=posB.position;
    }

    // Update is called once per frame
    void Update()
    {
        if(Vector2.Distance(transform.position,posA.position)< .1f)tragetPos=posB.position;
        if(Vector2.Distance(transform.position,posB.position)< .1f)tragetPos=posA.position;
        transform.position=Vector2.MoveTowards(transform.position,tragetPos,speed*Time.deltaTime);
    }
    private void OnTriggleEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("player"))
        {
            collision.transform.SetParent(this.transform);
        }
    }
    private void OnTriggleExit2D(Collider2D collision)
    {
        if(collision.CompareTag("player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
