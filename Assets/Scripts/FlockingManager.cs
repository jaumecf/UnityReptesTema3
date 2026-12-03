using UnityEngine;
using System.Collections.Generic;

public class FlockingManager : MonoBehaviour
{
    [Header("Configuració d'Instanciació")]
    public FlockingAgent agentPrefab;
    public int agentCount = 25;
    public float spawnRadius = 8f;
    public float arenaRadius = 15f;

    [Header("Pesos de Flocking (Ajust en temps real!)")]
    [Range(0f, 5f)] public float separationWeight = 2.2f;
    [Range(0f, 5f)] public float alignmentWeight = 1.2f;
    [Range(0f, 5f)] public float cohesionWeight = 1.0f;
    [Range(0f, 3f)] public float wanderWeight = 0.6f;

    [Header("Depredador / Cursor")]
    public Transform predatorTransform; // Opcional: arrossega un objecte o deixa buit per fer servir el ratolí
    public float fearRadius = 4.5f;
    [Range(0f, 10f)] public float fleeWeight = 4.5f;

    private List<FlockingAgent> _agents = new List<FlockingAgent>();
    private Camera _mainCam;
    private Vector3 _currentThreatPos;
    private bool _hasThreat;
    
    void Start()
    {
        _mainCam = Camera.main;

        // Instanciem els 25 drons/peixos amb posició i rotació aleatòries
        for (int i = 0; i < agentCount; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPos = transform.position + new Vector3(randomCircle.x, 0f, randomCircle.y);
            Quaternion randomRot = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            FlockingAgent newAgent = Instantiate(agentPrefab, spawnPos, randomRot, transform);
            newAgent.name = $"FlockAgent_{i + 1}";
            _agents.Add(newAgent);
        }
    }

    // Update is called once per frame
    void Update()
    {
UpdateThreatPosition();

        foreach (FlockingAgent member in _agents)
        {
            SteeringAgent steering = member.Agent;

            // 1. Les 3 forces socials de Reynolds (ponderades)
            Vector3 sep = member.Separation(_agents) * separationWeight;
            Vector3 ali = member.Alignment(_agents) * alignmentWeight;
            Vector3 coh = member.Cohesion(_agents) * cohesionWeight;

            // 2. Força base d'exploració perquè el banc es mogui
            Vector3 wander = steering.Wander() * wanderWeight;

            Vector3 totalForce = sep + ali + coh + wander;

            // 3. Contenció dins l'aquari/zona (si surten del radi, tornen suaument)
            if (Vector3.Distance(member.transform.position, transform.position) > arenaRadius)
            {
                totalForce += steering.Seek(transform.position) * 2f;
            }

            // 4. Força de FLEE quan s'acosta el depredador o el cursor
            if (_hasThreat)
            {
                float distToThreat = Vector3.Distance(member.transform.position, _currentThreatPos);
                if (distToThreat < fearRadius)
                {
                    // Com més a prop és el perill, més forta és la fugida
                    float panicFactor = 1f - (distToThreat / fearRadius);
                    totalForce += steering.Flee(_currentThreatPos) * (fleeWeight * panicFactor);
                }
            }

            // 5. El Motor aplica la suma resultant de totes les forces
            steering.ApplySteering(totalForce);
        }
    }

    // Detecta la posició del depredador (un Transform de l'escena o el ratolí sobre el pla Y=0)
    private void UpdateThreatPosition()
    {
        if (predatorTransform != null)
        {
            _currentThreatPos = predatorTransform.position;
            _hasThreat = true;
            return;
        }

        if (_mainCam != null)
        {
            Ray ray = _mainCam.ScreenPointToRay(Input.mousePosition);
            Plane groundPlane = new Plane(Vector3.up, transform.position);

            if (groundPlane.Raycast(ray, out float enter))
            {
                _currentThreatPos = ray.GetPoint(enter);
                _hasThreat = true;
                return;
            }
        }

        _hasThreat = false;
    }

    // Gizmos per visualitzar l'aquari i el radi de por del depredador/cursor
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 0.8f, 1f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, arenaRadius);

        if (_hasThreat)
        {
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.5f);
            Gizmos.DrawWireSphere(_currentThreatPos, fearRadius);
        }
    }
}