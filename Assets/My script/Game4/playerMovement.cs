using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    [Header(" Movement")]
    public float moveSpeed = 10f;
    [SerializeField] private float acceleration = .1f;
    [SerializeField] private float jumpHeight = 40f;
    private Rigidbody2D rb;
    private Animator animator;
    private bool jump = true;
     [Header(" palyer health")]
   
     [Header(" shooting")]
     public GameObject explosionprefebs;
    [SerializeField] private Transform shootpoint;
    [SerializeField] private float distance;
    [SerializeField] private LayerMask targetlayer;
    private LineRenderer lr;

    
    void Start()
    {
        rb = this.GetComponent<Rigidbody2D>();
       animator = this.GetComponent<Animator>();
       lr = this.GetComponent<LineRenderer>();
       lr.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
       
        moveSpeed += acceleration * Time.deltaTime;
        transform.Translate(new Vector2(1f,0f)* Time.deltaTime * moveSpeed);

        if(Input.GetKey(KeyCode.Space) && jump == true){
            Jump();
            jump = false;
        }
         if(Input.GetKeyDown(KeyCode.Return))
        {
          StartCoroutine(shoot()) ;
        }
    }

    IEnumerator shoot()
    {
        lr.enabled=true;
      RaycastHit2D hit =Physics2D.Raycast(shootpoint.position,shootpoint.right,distance,targetlayer);
      lr.SetPosition(0,shootpoint.position);
      if(hit)
      {
          lr.SetPosition(1,hit.point);
         Debug.Log("Player shot hit: " + hit.transform.name + " on layer: " + LayerMask.LayerToName(hit.collider.gameObject.layer)); // <--- NEW DEBUG LOG
    
         if (hit.collider.CompareTag("Enemy"))
           {
              Health  hitEnemy = hit.transform.GetComponent<Health>();
             if (hitEnemy != null)
               {
                  GameObject temp=Instantiate(explosionprefebs,hit.point,Quaternion.identity);
                 Destroy(temp,58f);
                 Debug.Log("Player found Enemy component on " + hit.transform.name + ". Dealing damage."); // <--- NEW DEBUG LOG
                 hitEnemy.TakeDamage(1);
                }
            }
         else
           {
             Debug.LogWarning("Player hit something, but no Enemy component found on " + hit.transform.name); // <--- NEW DEBUG LOG
           }
        }
    
      else 
      {
          lr.SetPosition(1,  shootpoint.position + shootpoint.right * distance);
      }
      yield return null;
      lr.enabled = false;
    }
     

    void Jump()
    {

        Vector2 velocity = rb.velocity;
        velocity.y = jumpHeight;
        rb.velocity = velocity;
        animator.SetBool("Jump", true);
    }
    

   

     private void OnCollisionEnter2D(Collision2D collision)
     {
        if(collision.gameObject.tag=="Ground")
        {
            jump = true;
            animator.SetBool("Jump", false);
        }
    }

    private void OnTriggerEnter2D (Collider2D other)
    {
        if(other.gameObject.tag=="Box")
        {

            FindObjectOfType<GroundSpawner>().SpawnGround();
        }
    }

    private void OnTriggerExit2D (Collider2D collision)
    {
        if(collision.gameObject.tag=="Box")
        {
            Destroy(collision.gameObject, 5f);
        }
    }
    void PlayerDie()
    {
        Debug.Log(this.transform.name + "plyaer dead");
    }
    

}