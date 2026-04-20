using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointPath : MonoBehaviour
{
    public List<Transform> waypoints = new List<Transform>();

    private void OnDrawGizmos()
    {
        if (waypoints == null) return;

        Gizmos.color = Color.red;

        for (int i = 0; i < waypoints.Count; i++)
        {
            if (waypoints[i] != null)
            {
                // Draw sphere at waypoint
                Gizmos.DrawSphere(waypoints[i].position, 0.3f);

                // Draw line to next waypoint
                if (i < waypoints.Count - 1)
                {
                    Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
                }
            }
        }
    }

    void Start()
    {

    }

    void Update()
    {

    }

}
