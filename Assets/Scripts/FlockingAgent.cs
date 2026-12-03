using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SteeringAgent))]
public class FlockingAgent : MonoBehaviour
{
    [Header("Radis de Percepció de Grup")]
    public float separationRadius = 1.8f;
    public float neighborRadius = 5f; // S'utilitza per a Alineació i Cohesió

    private SteeringAgent _agent;

    public SteeringAgent Agent => _agent;

    private void Awake()
    {
        _agent = GetComponent<SteeringAgent>();
    }

    // 1. SEPARACIÓ: Força de repulsió dels veïns massa propers
    public Vector3 Separation(List<FlockingAgent> neighbors)
    {
        Vector3 steering = Vector3.zero;
        int count = 0;

        foreach (FlockingAgent other in neighbors)
        {
            if (other == this) continue;
            float dist = Vector3.Distance(transform.position, other.transform.position);

            if (dist > 0f && dist < separationRadius)
            {
                Vector3 pushDir = (transform.position - other.transform.position).normalized;
                steering += pushDir / dist; // Més intens com més a prop estigui
                count++;
            }
        }

        if (count > 0)
        {
            steering /= count;
            steering = steering.normalized * _agent.maxSpeed - _agent.Velocity;
            steering = Vector3.ClampMagnitude(steering, _agent.maxForce);
        }

        return steering;
    }

    // 2. ALINEACIÓ: Iguala la direcció i velocitat mitjana del grup
    public Vector3 Alignment(List<FlockingAgent> neighbors)
    {
        Vector3 averageVelocity = Vector3.zero;
        int count = 0;

        foreach (FlockingAgent other in neighbors)
        {
            if (other == this) continue;
            float dist = Vector3.Distance(transform.position, other.transform.position);

            if (dist > 0f && dist < neighborRadius)
            {
                averageVelocity += other.Agent.Velocity;
                count++;
            }
        }

        if (count > 0)
        {
            averageVelocity /= count;
            Vector3 desiredVelocity = averageVelocity.normalized * _agent.maxSpeed;
            return Vector3.ClampMagnitude(desiredVelocity - _agent.Velocity, _agent.maxForce);
        }

        return Vector3.zero;
    }

    // 3. COHESIÓ: Empeny l'agent cap al centre de massa del grup
    public Vector3 Cohesion(List<FlockingAgent> neighbors)
    {
        Vector3 centerOfMass = Vector3.zero;
        int count = 0;

        foreach (FlockingAgent other in neighbors)
        {
            if (other == this) continue;
            float dist = Vector3.Distance(transform.position, other.transform.position);

            if (dist > 0f && dist < neighborRadius)
            {
                centerOfMass += other.transform.position;
                count++;
            }
        }

        if (count > 0)
        {
            centerOfMass /= count;
            // Reutilitzem el Seek de SteeringAgent per anar cap al centre del grup
            return _agent.Seek(centerOfMass);
        }

        return Vector3.zero;
    }
}