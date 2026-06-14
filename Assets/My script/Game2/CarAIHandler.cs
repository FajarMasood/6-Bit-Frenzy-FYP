using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CarAIHandler : MonoBehaviour
{
    public enum AIMODE { followPlayer, followWaypoints }

    [Header("AI Settings")]
    public AIMODE aiMode;
    public float maxSpeed = 16f;
    public bool isAvoidCar = true;

    [Header("Lap Settings")]
    public int lapComplete = 0;
    public int lapsToComplete = 3;

    [Header("UI Panels")]
    public GameObject winPanel;      // Assign local player Win panel
    public GameObject gameOverPanel; // Assign Game Over panel for AI

    [Header("Target / Waypoints")]
    public Transform targetTransform = null;
    public WayPointNode[] allWaypoints;
    private WayPointNode currentWaypoint = null;
    private WayPointNode previousWaypoint = null;

    // Components
    private CarController carController;
    private PolygonCollider2D polygonCollider;

    // Internal
    private Vector3 targetPosition = Vector3.zero;
    private bool raceFinished = false;

    // Static race flag to ensure only the first car triggers the panels
    public static bool raceOver = false;

    void Awake()
    {
        carController = GetComponent<CarController>();
        polygonCollider = GetComponentInChildren<PolygonCollider2D>();
        allWaypoints = FindObjectsOfType<WayPointNode>();
    }

    void Start()
    {
        if (aiMode == AIMODE.followPlayer)
        {
            targetTransform = GameObject.FindGameObjectWithTag("CarPlayer")?.transform;
            if (targetTransform == null)
                Debug.LogWarning("CarPlayer not found!");
        }
    }

    void FixedUpdate()
    {
        if (raceFinished || raceOver) return;

        Vector2 inputVector = Vector2.zero;

        switch (aiMode)
        {
            case AIMODE.followPlayer:
                FollowPlayer();
                break;
            case AIMODE.followWaypoints:
                FollowWaypoints();
                break;
        }

        inputVector.x = TurnTowardTarget();
        inputVector.y = ApplyThrottleOrBrake(inputVector.x);
        carController.SetInputVector(inputVector);
    }

    void FollowPlayer()
    {
        if (targetTransform != null)
            targetPosition = targetTransform.position;
    }

    void FollowWaypoints()
    {
        if (currentWaypoint == null)
        {
            currentWaypoint = FindClosestWaypoint();
            previousWaypoint = currentWaypoint;
        }

        if (currentWaypoint != null)
        {
            targetPosition = currentWaypoint.transform.position;
            float distanceToWaypoint = (targetPosition - transform.position).magnitude;

            if (distanceToWaypoint > 20)
            {
                Vector3 nearestPoint = FindNearestPointOnLine(previousWaypoint.transform.position, currentWaypoint.transform.position, transform.position);
                float segments = distanceToWaypoint / 20f;
                targetPosition = (targetPosition + nearestPoint * segments) / (segments + 1);
                Debug.DrawLine(transform.position, targetPosition, Color.cyan);
            }

            if (distanceToWaypoint <= currentWaypoint.minDistanceToReachWayPoint)
            {
                maxSpeed = (currentWaypoint.maxSpeed > 0) ? currentWaypoint.maxSpeed : 1000f;
                previousWaypoint = currentWaypoint;
                currentWaypoint = currentWaypoint.nextWaypointNode[Random.Range(0, currentWaypoint.nextWaypointNode.Count)];
            }
        }
    }

    WayPointNode FindClosestWaypoint()
    {
        return allWaypoints.OrderBy(wp => Vector3.Distance(transform.position, wp.transform.position)).FirstOrDefault();
    }

    float TurnTowardTarget()
    {
        Vector2 dir = targetPosition - transform.position;
        dir.Normalize();
        float angle = Vector2.SignedAngle(transform.up, dir) * -1;
        return Mathf.Clamp(angle / 45f, -1f, 1f);
    }

    float ApplyThrottleOrBrake(float inputX)
    {
        return (carController.GetVelocityMagnitude() > maxSpeed) ? 0f : 1.05f - Mathf.Abs(inputX);
    }

    Vector3 FindNearestPointOnLine(Vector3 start, Vector3 end, Vector3 point)
    {
        Vector3 lineDir = (end - start);
        float maxDist = lineDir.magnitude;
        lineDir.Normalize();
        float dot = Mathf.Clamp(Vector3.Dot(point - start, lineDir), 0f, maxDist);
        return start + lineDir * dot;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (raceFinished || raceOver) return;

        if (collision.CompareTag("FinishLine"))
        {
            lapComplete++;

            if (lapComplete >= lapsToComplete)
            {
                raceFinished = true;
                raceOver = true; // Mark race finished globally

                // Show panels based on car type
                if (CompareTag("CarPlayer"))
                {
                    if (winPanel != null) winPanel.SetActive(true);
                }
                else
                {   
                    if (CompareTag("AI"))
                   
                    {
                        if (gameOverPanel != null)  gameOverPanel.SetActive(true);
                    }
                }

                // Stop the car
                carController.SetInputVector(Vector2.zero);
            }
        }
    }
}
