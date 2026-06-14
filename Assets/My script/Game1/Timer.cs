using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
      
    [SerializeField] float currentTime;
      
       [SerializeField] Text Timertext;
       public GameObject Pannel;
       public GameObject player;
    // Start is called before the first frame update
    void Start()
    {
           

    }

    // Update is called once per frame
    void Update()
    {
          currentTime -= Time.deltaTime;
          int minutes=Mathf.FloorToInt(currentTime /60);
          int second=Mathf.FloorToInt(currentTime %60);
        Timertext.text=string.Format("{0:00}:{1:00}",minutes,second);
        if(currentTime > 0)
        {
            currentTime -= Time.deltaTime;
        }
        else if (currentTime < 0)
        {
            currentTime=0;
            Timertext.color=Color.red;
            Timertext.text="00:00";
            Gameover();
          
        }
          void Gameover()
            {
                 Debug.Log("player died");
                  if (player != null)
                 {
                   Destroy(player);
                  }
                  Pannel.SetActive(true);

            }

    }
}
