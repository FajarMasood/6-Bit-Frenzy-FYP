using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

public class CarLap : MonoBehaviour
{
    public Text carpositiontext;
    int passedCheckPointNumber = 0;
    float timeAtLastPassedCheckPoint = 0;

    int numberOfPassedcheckpoints = 0;
    bool isRaceCompleted = false;
     public GameObject winmenu; 

    int lapComplete = 0;
    const int lapToComplete = 3;
    int carposition = 0;
    bool isHideroutinRunning = false;
    float hideUIDelayTime = 0f;
    public IndividualLapDisplay lapDisplay; 

    public event Action<CarLap> OnPassCheckpoint;

    void Start()
    {
        
        if (lapDisplay == null && CompareTag("CarPlayer")) 
        {
            Debug.LogError($"CarLap ({gameObject.name}): IndividualLapDisplay not assigned in the Inspector!");
        }
        else if (lapDisplay != null)
        {
            UpdateLapUI(); // Initial update
        }
    }

    public void SetCarPosition(int position)
    {
        carposition = position;
    }

    public int GetNumberOfCheckPointsPassed()
    {
        return numberOfPassedcheckpoints;
    }

    public float GetTimeAtLastCheckPoint()
    {
        return timeAtLastPassedCheckPoint;
    }

    public bool IsRaceCompleted()
    {
        return isRaceCompleted;
    }

    IEnumerator ShowPositionCO(float delayUntilHidePosition)
    {
        hideUIDelayTime += delayUntilHidePosition;
        carpositiontext.text = carposition.ToString();
        carpositiontext.gameObject.SetActive(true);
        if (!isHideroutinRunning)
        {
            isHideroutinRunning = true;
            yield return new WaitForSeconds(hideUIDelayTime);
            carpositiontext.gameObject.SetActive(false);
            isHideroutinRunning = false;
            hideUIDelayTime = 0f;
        }
    }

    void UpdateLapUI()
    {
        if (lapDisplay != null)
        {
            lapDisplay.SetLapText($"LAP {lapComplete + 0}/{lapToComplete}");
        }
    }

    void OnTriggerEnter2D(Collider2D collider2D)
    {
        if (collider2D.CompareTag("CheckPoint"))
        {
            if (IsRaceCompleted())
            {
                return;
            }

            Checkpoint checkpoint = collider2D.GetComponent<Checkpoint>();

            if (checkpoint != null && passedCheckPointNumber + 1 == checkpoint.checkPointNumber)
            {
                passedCheckPointNumber = checkpoint.checkPointNumber;

                numberOfPassedcheckpoints++;

                timeAtLastPassedCheckPoint = Time.time;

                if (checkpoint.isFinishLine)
                {
                    passedCheckPointNumber = 0;
                    lapComplete++;
                    UpdateLapUI(); // Update the UI when a lap is completed

                    if (lapComplete >= lapToComplete)
                    {
                        isRaceCompleted = true;
                        if (winmenu != null)
                        {
                          winmenu.SetActive(true);
                        }
                      else
                        {
                         Debug.LogError("CarLap: Win Menu GameObject is not assigned in the Inspector!");
                        }
                    
                
                    }
                }

                OnPassCheckpoint?.Invoke(this);

                if (isRaceCompleted)
                {
                    StartCoroutine(ShowPositionCO(100f));
                }
                else
                {
                    StartCoroutine(ShowPositionCO(1.5f));
                }
            }
        }
    }
}