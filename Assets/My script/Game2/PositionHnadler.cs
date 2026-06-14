using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq; 

public class PositionHandler : MonoBehaviour
{
    public List<CarLap> carlaps = new List<CarLap>();

    // Start is called before the first frame update
    void Start()
    {
        // Use FindObjectsOfType to get all instances of CarLap
        CarLap[] carlapArray = FindObjectsOfType<CarLap>();
        carlaps = carlapArray.ToList(); // Convert the array to a List

        foreach (CarLap lapCounter in carlaps)
        {
            lapCounter.OnPassCheckpoint += OnPassCheckpoint;
        }
    }

    void OnPassCheckpoint(CarLap carlap)
    {
      carlaps=carlaps.OrderByDescending(s => s.GetNumberOfCheckPointsPassed()).ThenBy(s=>s.GetTimeAtLastCheckPoint()).ToList();
      int carPosition = carlaps.IndexOf(carlap)+1;

      carlap.SetCarPosition(carPosition);

    }
     
}

