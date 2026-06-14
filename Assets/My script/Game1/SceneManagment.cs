using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class Scene : MonoBehaviour
{
    public Button newGame;
    void start()
    {
        newGame.onClick.RemoveAllListeners();
        newGame.onClick.AddListener(NewGame);
    }
    public GameObject Gamepannel;

    public void NewGame()
    {
        // btnsound.Instance.PlayButtonSound();
        SceneManager.LoadScene("Profile");
    }

    public void Continue()
    {
        //btnsound.Instance.PlayButtonSound();
        SceneManager.LoadScene("ProfileSelection");
    }

    public void Exit()
    {
        //btnsound.Instance.PlayButtonSound();

#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Game1()
    {
        //btnsound.Instance.PlayButtonSound();
        SceneManager.LoadScene("SampleScene");
    }

    public void Game2()
    {
       // btnsound.Instance.PlayButtonSound();
        SceneManager.LoadScene("Dailogbox");
    }

    public void Game3()
    {
       // btnsound.Instance.PlayButtonSound();
        SceneManager.LoadScene("Puzzle");
    }

    public void Game4()
    {
       // btnsound.Instance.PlayButtonSound();
        SceneManager.LoadScene("Space Shooter");
    }

    public void Game5()
    {
        //btnsound.Instance.PlayButtonSound();
        SceneManager.LoadScene("Sliding puzzle");
    }

    public void Game6()
    {
       // btnsound.Instance.PlayButtonSound();
        SceneManager.LoadScene("Racing");
    }

    public void Setting()
    {
        //btnsound.Instance.PlayButtonSound();
        SceneManager.LoadScene("Setting");
    }

    public void Back()
    {
        //btnsound.Instance.PlayButtonSound();
        SceneManager.LoadScene("Menu");
    }
}

