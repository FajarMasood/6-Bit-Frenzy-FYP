using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SurfaceHandler : MonoBehaviour
{
    [Header("Surface detaction")]
    public LayerMask surfaceLayer;


   Collider2D[] surfaceColliderHit=new Collider2D[10];
   Surface.SurfaceType drivinggOnSurface=Surface.SurfaceType.Road;
   Vector3 lastSampledSurfacePosition = Vector3.one*1000;

    Collider2D carcollider;

     void Awake()
    {
       carcollider=GetComponent<Collider2D>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if((transform.position-lastSampledSurfacePosition).sqrMagnitude<0.75f)
        {
            return ;
        }
        ContactFilter2D contactfilter2D= new ContactFilter2D();
        contactfilter2D.layerMask=surfaceLayer;
        contactfilter2D.useLayerMask=true;
        contactfilter2D.useTriggers = true; 
     
       int numberOfHits = Physics2D.OverlapCollider(carcollider,contactfilter2D,surfaceColliderHit);
       float LastsurfaceZvalue=-1000;

       for ( int  i=0; i < numberOfHits; i++)
       {
        Surface surface = surfaceColliderHit[i].GetComponent<Surface>();
        if( surface.transform.position.z>LastsurfaceZvalue)
        {
             drivinggOnSurface = surface.surfacetype;
            LastsurfaceZvalue=surface.transform.position.z;
        }
       }
       if(numberOfHits==0)
       {
        drivinggOnSurface=Surface.SurfaceType.Road;
       }
       lastSampledSurfacePosition=transform.position;
       Debug.Log("$ Driving on {drivinggOnSurface}");



    }
}
