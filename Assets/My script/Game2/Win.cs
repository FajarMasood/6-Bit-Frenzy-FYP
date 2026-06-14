using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Win : MonoBehaviour
{
    [SerializeField] GameObject winmenu;
    CoinManager coinManager; 

    private bool gameWon = false;

    private void Awake()
    {
        coinManager = FindObjectOfType<CoinManager>(); // Find the GameManager instance in the scene
    }

    public void Home()
    {
        //btnsound.Instance.PlayButtonSound(); // 
        StartCoroutine(LoadMenuWithDelay());
    }

    IEnumerator LoadMenuWithDelay()
    {
        yield return new WaitForSeconds(0f);
        SceneManager.LoadScene("Pannel");
        Time.timeScale = 1;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
        //btnsound.Instance.PlayButtonSound(); // 
    }

    private void Update()
    {
        CheckWinCondition();
    }

    public void CheckWinCondition()
    {
        Debug.Log("CheckWinCondition() called.");
        if (/* player has reached the goal */ true && !gameWon)
        {
            WinGame();
            gameWon = true;
        }
    }

    private void WinGame()
    {
        Debug.Log("WinGame() called.");

        if (coinManager != null)
        {
            coinManager.OnGameWon(); // Call the OnGameWon function here
        }

        if (winmenu != null)
        {
            winmenu.SetActive(true);
        }

        Time.timeScale = 0;

        //  Play Win sound
       // btnsound.Instance.PlayWinSound();
    }
}
