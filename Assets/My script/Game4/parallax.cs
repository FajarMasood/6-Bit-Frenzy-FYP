using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class parallax : MonoBehaviour
{

    private float startPos;
    private float length;

     [SerializeField] private float parallaxEffect;
    [SerializeField] private GameObject cam;

    // Start is called before the first frame update
    void Start()
    {
       startPos=transform.position.x;
       length= this.GetComponent<SpriteRenderer>().bounds.size.x; 
    }

    // Update is called once per frame
    void Update()
    {
        float distance = cam.transform.position.x*parallaxEffect;
        transform.position=new Vector3(startPos + distance,transform.position.y,transform.position.z);
        float temp = cam.transform.position.x*(1+ parallaxEffect);
        if( temp > startPos+length)
        { 
            startPos+=length;

        }
    }
}
