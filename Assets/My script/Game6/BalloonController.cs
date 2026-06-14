using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalloonController : MonoBehaviour
{
    public float upSpeed;
    private BalloonManager balloonManager;
    private Animator animator; // Reference to the Animator component

    // This variable controls how long the pop animation plays before the balloon is destroyed.
    public float popAnimationDuration = 0.5f; // Adjust this value in the Inspector

    void Awake()
    {
        balloonManager = FindObjectOfType<BalloonManager>();
        animator = GetComponent<Animator>(); // Get the Animator component on this GameObject
    }

    void Update()
    {
        // If the balloon goes off-screen, it's counted as a miss.
        // Missed balloons are destroyed immediately without playing the pop animation.
        if (transform.position.y > 6.2f)
        {
            balloonManager.MissBalloon();
            Destroy(gameObject); // Destroy immediately if missed
        }
    }

    private void FixedUpdate()
    {
        transform.Translate(0, upSpeed, 0);
    }

    private void OnMouseDown()
    {
        // When the balloon is clicked, notify the BalloonManager
        balloonManager.PopBalloon();
        
        // Trigger the popping animation
        if (animator != null)
        {
            animator.SetTrigger("Pop"); // "Pop" will be the name of your Animator Trigger parameter
        }

        // Stop upward movement immediately so it stays in place for the animation
        upSpeed = 0; 
        
        // Disable the collider so it can't be clicked again while animating
        Collider2D col2D = GetComponent<Collider2D>();
        if (col2D != null)
        {
            col2D.enabled = false;
        }
        else
        {
            Collider col3D = GetComponent<Collider>(); // For 3D colliders if applicable
            if (col3D != null)
            {
                col3D.enabled = false;
            }
        }

        // Start the coroutine to destroy the balloon after the animation plays for 'popAnimationDuration' seconds.
        StartCoroutine(DestroyAfterAnimation());
    }

    // Coroutine to wait for the animation to finish and then destroy the GameObject
    private IEnumerator DestroyAfterAnimation()
    {
        // Wait for the specified duration of the pop animation
        yield return new WaitForSeconds(popAnimationDuration);

        // Destroy the GameObject after the wait
        Destroy(gameObject);
    }
}
