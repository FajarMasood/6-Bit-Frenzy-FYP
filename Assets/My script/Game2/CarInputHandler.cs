using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarInputHandler : MonoBehaviour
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
        switch(playernumber)
        {
            case 1:
             inputVector.x=Input.GetAxis("Horizontal_P1");
             inputVector.y=Input.GetAxis("Vertical_P1");
             break;
              case 2:
             inputVector.x=Input.GetAxis("Horizontal_P2");
             inputVector.y=Input.GetAxis("Vertical_P2");
             break;
              case 3:
             inputVector.x=Input.GetAxis("Horizontal_P3");
             inputVector.y=Input.GetAxis("Vertical_P3");
             break;
            
        }
         carController.SetInputVector(inputVector);
        
    }
}
