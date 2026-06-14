using UnityEngine;

public class Enemy : MonoBehaviour
{
 [SerializeField] private Transform player;
 [SerializeField] private float  attackDistance = 15f;
 [SerializeField] private Transform firepoint;
 
  [SerializeField] private LayerMask targetlayer;
  [SerializeField] private float startTime=1f;
  private float timeBetweenShoot;

  public int maxhealth =2;
  
  private Animator anim;

 public GameObject fireprefeb;


    void Start ()
    {
        timeBetweenShoot=startTime;
        anim=this.GetComponent<Animator>();
    }
     

 
   

    void Update()
    
    {
          if (maxhealth <= 0)
          {
            Die();
          }
     
        if (Vector2.Distance(transform.position,player.position)<= attackDistance) 
         {
            if(timeBetweenShoot<=0f)
            {
               Shoot();
                timeBetweenShoot=startTime;
            }
            else 

            {
                timeBetweenShoot-= Time.deltaTime;
            }

             
         }
       
    
    }
    void Shoot()
    {
       Instantiate(fireprefeb,firepoint.position,firepoint.rotation);

    }
    public void TakeDamage(int damage)
    {
         
        Debug.Log(this.transform.name + " - Before Damage: " + maxhealth); // New debug line 1
        maxhealth -= damage;
        Debug.Log(this.transform.name + " - After Damage: " + maxhealth);  // New debug line 2

        if (maxhealth <= 0)
        {
            Die();
            Debug.Log(this.transform.name + " - Health is zero or less. Calling Die()."); // New debug line 3
           
        }
        else
        {
            Debug.Log(this.transform.name + " - Still alive. Health: " + maxhealth); // New debug line 4
        }
    }
    
    void Die()
    {
        if(maxhealth<=0)
        {
              anim.SetTrigger("Dead");
            //BoxCollider2D boxcollider=this.GetComponent<BoxCollider2D>();
            //boxcollider.enabled=false;
              Destroy(this.gameObject,10f);
        }
       
       
    }
}


