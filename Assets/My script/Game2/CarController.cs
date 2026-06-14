using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Car Setting")]
    public float driftFactor=0.95f;
    public float accelerationFactor=30.0f;
    public  float turnFactor=2.5f;

    //local variables
    float accelerationInput=0;
    float steeringInput=0;
    float roationAngle=0;
    float maaxSpeed=15;
    float  velocityVsUp=0;

     


    //componets
    Rigidbody2D carRigidbody2D;
    
    void Awake()
    {

        carRigidbody2D=GetComponent<Rigidbody2D>();
    }
    // Start is called before the first frame update




    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        ApplyEngineForce();

        KillOrganalVelocity();

        ApplySteering();
    }
    void ApplyEngineForce()
    {
        velocityVsUp=Vector2.Dot(transform.up,carRigidbody2D.velocity);
        if(velocityVsUp>maaxSpeed&&accelerationInput>0)
        {
            return;
        }
         if(velocityVsUp< -maaxSpeed*0.5f && accelerationInput<0)
        {
            return;
        }
        if(carRigidbody2D.velocity.sqrMagnitude> maaxSpeed* maaxSpeed && accelerationInput >0)
        {
            return;
        }

        if(accelerationInput==0)
        {
            carRigidbody2D.drag=Mathf.Lerp(carRigidbody2D.drag,3.0f,Time.fixedDeltaTime*3);
        }
        else
        {
            carRigidbody2D.drag=0;
        }
        Vector2 eningeForceVector=transform.up*accelerationInput*accelerationFactor;

        carRigidbody2D.AddForce(eningeForceVector,ForceMode2D.Force);
    }
    void ApplySteering()
    {
        float minSpeedBeforeAllowTurningFactor=(carRigidbody2D.velocity.magnitude/8);
        minSpeedBeforeAllowTurningFactor=Mathf.Clamp01(minSpeedBeforeAllowTurningFactor);
        roationAngle-=steeringInput*turnFactor*minSpeedBeforeAllowTurningFactor;

        carRigidbody2D.MoveRotation(roationAngle);
    }

    void KillOrganalVelocity()
   {
        Vector2 forwardVelocity=transform.up*Vector2.Dot(carRigidbody2D.velocity,transform.up);
        Vector2 rightVelocity=transform.right*Vector2.Dot(carRigidbody2D.velocity,transform.right);
        carRigidbody2D.velocity=forwardVelocity+rightVelocity*driftFactor;    
    }

        float GetLateralVelocity()
       {
        return Vector2.Dot(transform.right, carRigidbody2D.velocity);
        }


         public float GetVelocityMagnitude()
         {
            return carRigidbody2D.velocity.magnitude;
         }



      public bool isTireScreeching(out float lateralVelocity, out bool isBraking)
    {
        lateralVelocity = GetLateralVelocity();
        isBraking = false;

        if (accelerationInput < 0 && velocityVsUp > 0 && carRigidbody2D.velocity.magnitude > 1f) // Added speed check
        {
            isBraking = true;
            return true;
        }

        if (Mathf.Abs(lateralVelocity) > 4.0f)
        {
            return true;
        }

        return false;
    }

    public void SetInputVector(Vector2 inputVector)
    {
        steeringInput = inputVector.x;
        accelerationInput = inputVector.y;
    }

}
