
using UnityEngine;
using UnityEngine.UI; // Needed for Image

public class healthbar : MonoBehaviour
{
    [SerializeField] private Health playerHealth; 
    [SerializeField] private Image totalhealthbar; 
    [SerializeField] private Image currenthealthbar; 

    private void Start()
    {
        // Safety check: Ensure playerHealth is assigned
        if (playerHealth == null)
        {
            playerHealth = FindObjectOfType<Health>();
            if (playerHealth == null)
            {
                Debug.LogError("Player Health (Health.cs) reference not found in Healthbar script! Please assign in Inspector.");
                return;
            }
        }

        totalhealthbar.fillAmount = playerHealth.currentHealth /10;
  }

    private void Update()
    {
        
        if (playerHealth != null) 
        {
            currenthealthbar.fillAmount = playerHealth.currentHealth / 10;
        }
    }
}