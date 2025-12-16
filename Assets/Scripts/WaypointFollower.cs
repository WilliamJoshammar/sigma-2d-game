using UnityEngine;

public class WaypointFollower : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    private int i = 0;
    void Start()
    {

    }

    void Update()
    {
        if (Vector2.Distance(transform.position, waypoints[i].position) < 0.1f)
        {
            if (i >= waypoints.Length -1)
            {
                i = 0;
            }
            else
            {
                i++;
            }
        }
        transform.position = Vector2.MoveTowards(transform.position, waypoints[i].position, 3f * Time.deltaTime);
    }
}
