using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarInputHandler1 : MonoBehaviour
{
     public int playernumber=1;
     CarController carController;

     void Awake()
     {
        carController=GetComponent<CarController>();

     }
     // Update is called once per frame
    void Update()
    {
        Vector2 inputVector=Vector2.zero;
         carController.SetInputVector(inputVector);
        
    }
}
