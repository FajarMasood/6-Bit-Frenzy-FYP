using UnityEngine;
using System.Collections.Generic;

public class WayPointNode : MonoBehaviour
{
    public float nodeRadius = 1.0f;
   public float  minDistanceToReachWayPoint= 10f;
   public  float maxSpeed = 0f;
    public Color nodeColor = Color.cyan;
    public List<WayPointNode> nextWaypointNode;

    private void OnDrawGizmos()
    {
        Gizmos.color = nodeColor;
        Gizmos.DrawSphere(transform.position, nodeRadius);
        if(nextWaypointNode !=null)
        {
            foreach(WayPointNode nextWaypointNode in nextWaypointNode)
            {
                if(nextWaypointNode !=null)
                {
                    Gizmos.DrawLine(transform.position,nextWaypointNode.transform.position);
                }
            }
        }
    }
}