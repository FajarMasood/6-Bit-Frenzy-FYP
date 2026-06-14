using UnityEngine;
using UnityEngine.UI;

public class IndividualLapDisplay : MonoBehaviour
{
    public Text lapTextUI; // Assign this in the Inspector

    private void Awake()
    {
       lapTextUI = GetComponentInChildren<Text>();

        if (lapTextUI == null)
        {
            Debug.LogError($"IndividualLapDisplay: Text component not found on {gameObject.name}!");
            enabled = false;
        }
    }

    public void SetLapText(string text)
    {
        if (lapTextUI != null)
        {
            lapTextUI.text = text;
        }
        else
        {
            Debug.LogWarning($"IndividualLapDisplay: lapTextUI is not assigned on {gameObject.name}.");
        }
    }
}