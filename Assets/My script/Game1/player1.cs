using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;


public class player1 : MonoBehaviour
{
      public Rigidbody2D rb;
      public Animator animator;
      public float movement;
      public float speed=5f;
      public float jumpHeight=7f;
      public bool isGround=true;
      private bool facingright=true;
      public Text iconText;
      public int currentCherrie=0;
      public GameObject GameOver;
       public GameObject winmenu;
      AudioManager audioManager;

      
      private void Awake()
      {
        audioManager=GameObject.FindGameObjectWithTag("audiogame1").GetComponent<AudioManager>();
      }
      
    
    // Update is called once per frame.2
    void Update()
    {
        iconText.text=currentCherrie.ToString();
         movement=Input.GetAxis("Horizontal");
        transform.position+=new Vector3(movement*Time.deltaTime*speed,0f,0f);
        Flip();
        

        if(Input.GetKey(KeyCode.Space) && isGround)
        {
            Jump();
            animator.SetBool("Jump",true);
            isGround=false;
        } 

        if( Mathf.Abs(movement) > .1f)
        {
            animator.SetFloat("Run",1f);
        }
        else if (movement < .1f)
        {
             animator.SetFloat("Run",0f);
        }
        
        
    }
    void Jump()
   {
    audioManager.PlaySFX(audioManager.Jump);
        Vector2 velocity=rb.velocity;
        velocity.y=jumpHeight;
        rb.velocity=velocity;
    }
    void Flip()
    {
        
        if(movement< 0f && facingright)
        {
            transform.eulerAngles=new Vector3(0f,-180f,0f);
            facingright=false;
             audioManager.PlaySFX(audioManager.Flip);
            

        }
        else  if(movement > 0f && facingright==false)
        {
            transform.eulerAngles=new Vector3(0f,0f,0f);
            facingright=true;
            audioManager.PlaySFX(audioManager.Flip);
        }

    }



   void OnCollisionEnter2D(Collision2D other)
   {
     if(other.collider.tag=="Ground")
       {
    
          isGround=true;
          animator.SetBool("Jump", false);
          this.transform.parent=other.transform;
        }
     if(other.collider.tag=="Saw"||other.collider.tag=="Spike")
      {
        audioManager.PlaySFX(audioManager.Die);
       Die();
      }
   }
    
     
      void OnTriggerEnter2D(Collider2D other)
     {
        audioManager.PlaySFX(audioManager.Carry);
        if(other.tag=="cherries")
        {     currentCherrie++;
              Destroy(other.gameObject);
        }
          if(other.tag=="cup")
          {

              winmenu.SetActive(true);
          }

     
     }
     void  Die()
    {
        audioManager.PlaySFX(audioManager.Die);
        Destroy(this.gameObject);
        //yield return new WaitForSeconds(2f);
        GameOver.SetActive(true);
        Time.timeScale = 0;

    }
}