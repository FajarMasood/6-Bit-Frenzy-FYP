using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    public GameObject pausemenu;
    public GameObject dailogmenu;


    public void Pausebtn()
    {
        pausemenu.SetActive(true);
        Time.timeScale = 0;
       // btnsound.Instance.PlayButtonSound(); 
    }

    public void Resume()
    {
        pausemenu.SetActive(false);
        Time.timeScale = 1;
      //  btnsound.Instance.PlayButtonSound(); 
    }

    public void Home()
    {
        SceneManager.LoadScene("Pannel");
        Time.timeScale = 1;
        //btnsound.Instance.PlayButtonSound();  
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
       // btnsound.Instance.PlayButtonSound(); 
       } 
    
    public void reloader()
    {
      
      SceneManager.LoadScene("BalloonPooper");
        Time.timeScale = 1;
       
    }
}

