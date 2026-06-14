using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class patroling : MonoBehaviour
{
    [Header("patrol point")]
   [SerializeField] private  Transform leftEdge;
   [SerializeField] private Transform RightEdge;
   [Header("Enemy")]
    [SerializeField] private Transform enemy;
    [Header("movement parameter")]
     [SerializeField] private float speed;
     private Vector3 initScale;
     private bool movingleft;
    [SerializeField] private Animator anim;
    [Header("idle behaviour")]
    [SerializeField] private float idleDuration;
    private float idleTimer;
     void Awake()
     {
        initScale=enemy.localScale;
     }
      private  void OnDisable()
     {

        anim.SetBool("moving",false);
     }


     void Update()
     {
        if(movingleft)
        {
            if(enemy.position.x >= leftEdge.position.x)
             {
             MoveIndirection(-1);  
             }
             else
             {
                DirectionChange();
             }
        }
        else 
        {   
            if(enemy.position.x <= RightEdge.position.x)
             {
             MoveIndirection(1);
             }
               else
             {
                DirectionChange();
             }

        }
       
     }
     private void DirectionChange()
     {
        anim.SetBool("moving",false);

        idleTimer += Time.deltaTime;
        if(idleTimer > idleDuration)
        {
             movingleft =!movingleft;
             idleTimer = 0;
        }
       
     }

     private void MoveIndirection(int direction)
     {
        idleTimer = 0;
        anim.SetBool("moving",true);
        enemy.localScale= new Vector3( Mathf.Abs(initScale.x) * direction ,initScale.y, initScale.z);
        enemy.position=new Vector3(enemy.position.x + Time.deltaTime *direction*speed
            ,enemy.position.y,enemy.position.z);
     }



 }
