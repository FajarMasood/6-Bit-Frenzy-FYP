using UnityEngine;
using UnityEngine.UI;   // <-- ye rehna chahiye

public class PannelUIHandler : MonoBehaviour
{
    public Text playerNameText;  // Legacy UI Text
    public Text coinsText;

    void Start()
    {
        if (ProfileManager.Instance != null && ProfileManager.Instance.currentProfile != null)
        {
            playerNameText.text = "Player: " + ProfileManager.Instance.currentProfile.playerName;
            coinsText.text = "Coins: " + ProfileManager.Instance.currentProfile.coins;
        }
    }
}
