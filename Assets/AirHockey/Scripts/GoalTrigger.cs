using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public bool isPlayerGoal; // true if this is the AI scoring goal

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Puck"))
        {
            GoalManager gm = FindObjectOfType<GoalManager>();

            if (isPlayerGoal)
                gm.AIScored();
            else
                gm.PlayerScored();
        }
    }
}
