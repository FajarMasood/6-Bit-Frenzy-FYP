using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;


public class GameOver : MonoBehaviour
{
    btnsound audioManager;
      private void Awake()
      {
        audioManager=GameObject.FindGameObjectWithTag("btnsound").GetComponent<btnsound>();
      }
   

 public void Retry()
     
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
       // btnsound.Instance.PlayButtonSound(); 
 }
 public void Menu()
 {
    SceneManager.LoadScene("Pannel");
     //audioManager.PlaySFX(audioManager.BTN);
 }
}
