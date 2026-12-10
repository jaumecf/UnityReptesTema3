using UnityEngine;
using UnityEngine.AI;

public class DronePatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    private NavMeshAgent agent;
    private Transform currentTarget;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        // Guardem la posició inicial com a Punt A
        GameObject startMarker = new GameObject("PointA_Start");
        startMarker.transform.position = transform.position;
        pointA = startMarker.transform;

        currentTarget = pointB;
        agent.SetDestination(currentTarget.position);
    }

    void Update()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.6f)
        {
            currentTarget = (currentTarget == pointB) ? pointA : pointB;
            agent.SetDestination(currentTarget.position);
        }
    }
}