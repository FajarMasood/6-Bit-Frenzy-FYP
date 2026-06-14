using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightEnemy : MonoBehaviour
{
   [SerializeField] private float attackCooldown;
   [SerializeField] private float range;
    [SerializeField] private float colliderDistance;

   [SerializeField] private float damage;
   [SerializeField] private BoxCollider2D boxcollider;
   [SerializeField] private LayerMask playerlayer;

   private float cooldownTimer = Mathf.Infinity;
   Animator anim;
   private Health playerhealth;
   private  patroling enemyPatrol;
   void Awake()
   {
    anim= GetComponent<Animator>();
    enemyPatrol= GetComponentInParent<patroling>();
   }

   private void Update()
   {
    cooldownTimer  += Time.deltaTime;
    //attack only when player in sight?
     if(PlayerInSight())
      {
         if(cooldownTimer  >= attackCooldown)
        {
          cooldownTimer=0;
          anim.SetTrigger("attack");
          Debug.Log("Attack Trigger");
        }
      }
        if(enemyPatrol!=null)
        {
          enemyPatrol.enabled=! PlayerInSight();
        }
    }
   
      private bool PlayerInSight()
    {
        RaycastHit2D hit= Physics2D.BoxCast(boxcollider.bounds.center + transform.right*range*transform.localScale.x*colliderDistance,
        new Vector3 (boxcollider.bounds.size.x*range,boxcollider.bounds.size.y,boxcollider.bounds.size.z),
        0,Vector2.left,0,playerlayer);
        if(hit.collider!=null)
        {
            playerhealth = hit.transform.GetComponent<Health>();
        }
       return hit.collider != null;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color =  Color.red;
        Gizmos.DrawWireCube(boxcollider.bounds.center + transform.right*range*transform.localScale.x*colliderDistance,  
            new Vector3 (boxcollider.bounds.size.x*range,boxcollider.bounds.size.y,boxcollider.bounds.size.z));
    }
    private void PlayerDamage()
    {
        if(PlayerInSight())
        {
            playerhealth.TakeDamage((int)damage);
        }
    }
}
