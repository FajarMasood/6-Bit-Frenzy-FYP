using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BalloonManager : MonoBehaviour
{
    private int score = 0;
    private int missedCount = 0;
    private bool isGameOver = false;

    public GameObject balloonPrefab;
    public Text scoreText;
    public Text missedText;
    public GameObject gameOverPanel; 
    public AudioSource audioSource;
    public float spawnDelay = 1.0f;

    void Start()
    {
        UpdateUI();
        gameOverPanel.SetActive(false); 

        StartCoroutine(SpawnNewBalloonCoroutine());
    }

    public void PopBalloon()
    {
        if (isGameOver) return;

        score++;
        audioSource.Play();
        UpdateUI();
        StartCoroutine(SpawnNewBalloonCoroutine());
    }

    public void MissBalloon()
    {
        if (isGameOver) return;

        missedCount++;
        UpdateUI();

        if (missedCount >= 20)
        {
            GameOver();
            return;
        }

        StartCoroutine(SpawnNewBalloonCoroutine());
    }

    private IEnumerator SpawnNewBalloonCoroutine()
    {
        if (isGameOver) yield break;

        yield return new WaitForSeconds(spawnDelay);
        float randomX = Random.Range(-8.1f, 8.1f);
        Instantiate(balloonPrefab, new Vector2(randomX, -10), Quaternion.identity);
    }

    private void UpdateUI()
    {
        scoreText.text = score.ToString();
        missedText.text = missedCount.ToString();
    }

    private void GameOver()
    {
        isGameOver = true;
        gameOverPanel.SetActive(true); 
        StopAllCoroutines(); 
    }
}
