using UnityEngine;
using UnityEngine.UI;

public class LapManager : MonoBehaviour
{
    public int currentLap = 0;
    public int totalLaps = 3;
    public Text lapText;
    public GameObject winPanel; // Add this line
    private bool finishLineActive = false;

    void Start()
    {
        UpdateLapText();
        Invoke("ActivateFinishLine", 2f);
        winPanel.SetActive(false); // Add this line
    }

    void ActivateFinishLine()
    {
        finishLineActive = true;
    }

    public void OnPassCheckpoint(bool isFinishLine)
    {
        if (isFinishLine && finishLineActive)
        {
            currentLap++;
            if (currentLap >= totalLaps)
            {
    
                winPanel.SetActive(true); // Add this line
            }
        }
        UpdateLapText();
    }

    void UpdateLapText()
    {
        lapText.text = "LAP " + currentLap + "/" + totalLaps;
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("FinishLine"))
        {
            OnPassCheckpoint(true);
        }
    }
}