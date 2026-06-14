using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public int coinsPerWin = 10;

    // This method should be called when the player wins a game.
    // You'll need to integrate this call into your game's win condition logic.
    public void OnGameWon()
    {
        if (ProfileManager.Instance != null)
        {
            ProfileManager.Instance.AddCoins(coinsPerWin);
            Debug.Log("Player " + ProfileManager.Instance.currentProfile.playerName + " won and received " + coinsPerWin + " coins! Total coins: " + ProfileManager.Instance.currentProfile.coins);
        }
        else
        {
            Debug.LogError("ProfileManager instance not found. Cannot add coins.");
        }
    }
}