using UnityEngine;

public class AIPlayer : MonoBehaviour
{
    public Transform puck;
    public Transform opponentGoal; // goal AI should score into
    public Transform ownGoal;      // AI's own goal (to defend)
    public Transform boundaryHolder;

    Rigidbody2D rb;
    Boundary aiBoundary;

    float speed = 5f;
    float cornerThreshold = 0.7f; // how close puck must be to wall to trigger angle shot
    float defenseRange = 2.0f;    // if puck is close to own goal, AI defends

    struct Boundary
    {
        public float Up, Down, Left, Right;
        public Boundary(float up, float down, float left, float right)
        {
            Up = up; Down = down; Left = left; Right = right;
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        aiBoundary = new Boundary(
            boundaryHolder.GetChild(0).position.y,
            boundaryHolder.GetChild(1).position.y,
            boundaryHolder.GetChild(2).position.x,
            boundaryHolder.GetChild(3).position.x
        );
    }

    void FixedUpdate()
    {
        Vector2 target;

        // --- Defense mode: if puck is too close to own goal ---
        if (Vector2.Distance(puck.position, ownGoal.position) < defenseRange)
        {
            // Stand between puck and own goal
            Vector2 defendDir = (puck.position - ownGoal.position).normalized;
            target = (Vector2)ownGoal.position + defendDir * 1.0f;
        }
        else
        {
            // --- Normal behavior ---
            bool nearWall = Mathf.Abs(puck.position.x - aiBoundary.Left) < cornerThreshold ||
                            Mathf.Abs(puck.position.x - aiBoundary.Right) < cornerThreshold;
            bool nearTopOrBottom = Mathf.Abs(puck.position.y - aiBoundary.Up) < cornerThreshold ||
                                   Mathf.Abs(puck.position.y - aiBoundary.Down) < cornerThreshold;

            if (puck.position.x >= aiBoundary.Left && puck.position.x <= aiBoundary.Right)
            {
                if (nearWall && nearTopOrBottom)
                {
                    // Corner case: move slightly off to hit at an angle
                    Vector2 offset = new Vector2(0, (puck.position.y > transform.position.y) ? -1f : 1f);
                    target = (Vector2)puck.position + offset;
                }
                else
                {
                    // Normal attack: always aim toward opponent goal
                    float approachOffset = 0.5f;
                    Vector2 directionToOpponentGoal = (opponentGoal.position - puck.position).normalized;

                    // Stay BEHIND puck relative to opponent goal, not own goal
                    target = (Vector2)puck.position - directionToOpponentGoal * approachOffset;
                }
            }
            else
            {
                // Default fallback: defensive positioning
                Vector2 defendDir = (puck.position - ownGoal.position).normalized;
                target = (Vector2)ownGoal.position + defendDir * 1.0f;
            }
        }

        // Clamp target inside AI’s area
        target = new Vector2(
            Mathf.Clamp(target.x, aiBoundary.Left, aiBoundary.Right),
            Mathf.Clamp(target.y, aiBoundary.Down, aiBoundary.Up)
        );

        // Move AI
        Vector2 moveDirection = target - (Vector2)transform.position;
        if (moveDirection.magnitude > 0.05f)
            rb.velocity = moveDirection.normalized * speed;
        else
            rb.velocity = Vector2.zero;
    }
}
