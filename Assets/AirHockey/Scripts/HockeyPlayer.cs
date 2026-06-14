using UnityEngine;

public class HockeyPlayer : MonoBehaviour
{
    Rigidbody2D rb;
    public Transform BoundaryHolder;

    Boundary playerBoundary;

    public float speed = 8f; // movement speed

    // Struct for holding movement boundaries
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

        // Initialize the player boundary using the child positions.
        playerBoundary = new Boundary(
            BoundaryHolder.GetChild(0).position.y,
            BoundaryHolder.GetChild(1).position.y,
            BoundaryHolder.GetChild(2).position.x,
            BoundaryHolder.GetChild(3).position.x);
    }

    void FixedUpdate()
    {
        // Get input from Arrow keys
        float moveX = 0f;
        float moveY = 0f;

        if (Input.GetKey(KeyCode.LeftArrow)) moveX = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) moveX = 1f;
        if (Input.GetKey(KeyCode.UpArrow)) moveY = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) moveY = -1f;

        // Movement vector
        Vector2 moveDirection = new Vector2(moveX, moveY).normalized;

        // Apply movement
        rb.velocity = moveDirection * speed;

        // Clamp position so player stays in boundary
        Vector2 clampedPos = new Vector2(
            Mathf.Clamp(transform.position.x, playerBoundary.Left, playerBoundary.Right),
            Mathf.Clamp(transform.position.y, playerBoundary.Down, playerBoundary.Up));

        transform.position = clampedPos;
    }
}
