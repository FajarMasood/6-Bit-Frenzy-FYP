using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
   [Header("Health")]
    public float startingHealth; 
    public float currentHealth;
    Animator anim;
    [Header("iframes")]
    [SerializeField] private float iframDurantion;
    [SerializeField] private int nnumberOfFlashes;
    private SpriteRenderer spriterend;
    private bool dead;

   
    void Awake()
    {
        currentHealth =  startingHealth;
        anim= GetComponent<Animator>();
        spriterend=GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(int damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, startingHealth);

        if (currentHealth > 0)
        {
            anim.SetTrigger("hurt");
            StartCoroutine(Invurnerbility());
        }
        else
        {
           if(!dead)
           {
             anim.SetTrigger("die");
            Debug.Log(gameObject.name + " is dead."); 
            //enemy
            if(GetComponent<patroling>()!=null)
            {
                 GetComponent<patroling>().enabled=false;
            }
            if(GetComponent<KnightEnemy>()!=null)
            {
                GetComponent<KnightEnemy >().enabled=false;
            }
            dead=true;
            
           }
           
        }
    }

   private IEnumerator Invurnerbility()
   {
        Physics2D.IgnoreLayerCollision(8,6,true);
        for(int i =0; i<nnumberOfFlashes;i++)
        {
            spriterend.color= new Color(1,0,0,0.8f);
            yield return new WaitForSeconds(iframDurantion/nnumberOfFlashes * 2);
            spriterend.color= new Color(1,1,1,1);
             yield return new WaitForSeconds(iframDurantion/nnumberOfFlashes * 2);

        }
        Physics2D.IgnoreLayerCollision(8,6,false);


   }
}