using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class projectile : MonoBehaviour
{
   [SerializeField] private float speed;
   private bool hit;
   private BoxCollider2D collider;
   private Animator anim;
   void Awake()
   {
    anim =GetComponent<Animator>();
    collider=GetComponent<BoxCollider2D>();
   }
   private void Update()
   {
    if(hit) return;
    float movementSpeed=speed*Time.deltaTime;
    transform.Translate(movementSpeed,0,0);
   }
   private void OnTriggerEnter2D(Collider2D collision)
   {
    hit = true;
    collider.enabled=false;
    anim.SetTrigger("explode");
   }
   
}
