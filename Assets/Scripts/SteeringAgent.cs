using UnityEngine;

public class SteeringAgent : MonoBehaviour
{
    [Header("Paràmetres de Moviment")]
    public float maxSpeed = 6f;
    public float maxForce = 12f;

    [Header("Arrive")]
    public float slowingRadius = 3f;

    [Header("Wander")]
    public float wanderCircleDistance = 2.5f;
    public float wanderCircleRadius = 1.5f;
    public float wanderJitter = 40f; // Graus de variació per segon

    private Vector3 _velocity;
    private float _wanderAngle;

    // Propietat pública perquè altres scripts (com FlockingAgent o Pursuit) llegeixin la velocitat
    public Vector3 Velocity => _velocity;

    // A dalt de SteeringAgent:
    private CharacterController _controller;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }
    private void Start()
    {
        _wanderAngle = Random.Range(0f, 360f);
    }

    // 1. SEEK: Accelera cap a un punt fix
    public Vector3 Seek(Vector3 targetPos)
    {
        Vector3 desiredVelocity = (targetPos - transform.position).normalized * maxSpeed;
        return Vector3.ClampMagnitude(desiredVelocity - _velocity, maxForce);
    }

    // 2. FLEE: Accelera en direcció oposada a una amenaça
    public Vector3 Flee(Vector3 threatPos)
    {
        Vector3 desiredVelocity = (transform.position - threatPos).normalized * maxSpeed;
        return Vector3.ClampMagnitude(desiredVelocity - _velocity, maxForce);
    }

    // 3. ARRIVE: Com Seek, però frena suaument dins el radi de frenada
    public Vector3 Arrive(Vector3 targetPos)
    {
        Vector3 toTarget = targetPos - transform.position;
        float distance = toTarget.magnitude;
        if (distance < 0.05f) return Vector3.zero;

        float rampedSpeed = maxSpeed * (distance / slowingRadius);
        float clippedSpeed = Mathf.Min(rampedSpeed, maxSpeed);

        Vector3 desiredVelocity = (toTarget / distance) * clippedSpeed;
        return Vector3.ClampMagnitude(desiredVelocity - _velocity, maxForce);
    }

    // 4. PURSUIT: Prediu la posició futura de l'objectiu per interceptar-lo
    public Vector3 Pursuit(Transform target, Vector3 targetVelocity)
    {
        Vector3 toTarget = target.position - transform.position;
        float distance = toTarget.magnitude;

        // Temps estimat d'intercepció T = distància / velocitat màxima
        float predictionTime = distance / maxSpeed;
        Vector3 futurePosition = target.position + targetVelocity * predictionTime;

        return Seek(futurePosition);
    }

    // 5. EVADE: Prediu la posició futura del perseguidor per esquivar-lo
    public Vector3 Evade(Transform pursuer, Vector3 pursuerVelocity)
    {
        Vector3 toPursuer = pursuer.position - transform.position;
        float distance = toPursuer.magnitude;

        float predictionTime = distance / maxSpeed;
        Vector3 futurePosition = pursuer.position + pursuerVelocity * predictionTime;

        return Flee(futurePosition);
    }

    // 6. WANDER: Projecta un cercle al davant i mou un punt sobre la seva circumferència
    public Vector3 Wander()
    {
        _wanderAngle += Random.Range(-1f, 1f) * wanderJitter * Time.deltaTime;

        Vector3 forward = _velocity.sqrMagnitude > 0.01f ? _velocity.normalized : transform.forward;
        Vector3 circleCenter = transform.position + forward * wanderCircleDistance;

        Vector3 displacement = new Vector3(
            Mathf.Cos(_wanderAngle * Mathf.Deg2Rad),
            0f,
            Mathf.Sin(_wanderAngle * Mathf.Deg2Rad)
        ) * wanderCircleRadius;

        Vector3 wanderTarget = circleCenter + displacement;
        return Seek(wanderTarget);
    }
    
    public Vector3 WanderPerlinNoise()
    {
        // PerlinNoise genera un valor continu i suau entre 0 i 1 (evita que els aleatoris s'anul·lin)
        float noise = Mathf.PerlinNoise(Time.time * 0.6f, GetInstanceID() * 0.13f);
        
        // Convertim el [0, 1] a un angle relatiu entre -120° i +120° respecte al davant de l'agent
        float relativeAngle = (noise - 0.5f) * 240f;

        Vector3 forward = _velocity.sqrMagnitude > 0.01f ? _velocity.normalized : transform.forward;
        Vector3 circleCenter = transform.position + forward * wanderCircleDistance;

        // Rotem la direcció frontal segons l'angle relatiu calculat
        Vector3 displacement = Quaternion.Euler(0f, relativeAngle, 0f) * forward * wanderCircleRadius;

        Vector3 wanderTarget = circleCenter + displacement;
        return Seek(wanderTarget);
    }
    
    // WANDER ACOTAT (Tethered Wander): Deambula lliurement, però torna si surt del radi
    public Vector3 WanderInArea(Vector3 anchorPoint, float maxRadius, float returnWeight = 1.5f)
    {
        // 1. Força base de deambulació orgànica
        Vector3 wanderForce = Wander();

        // 2. Comprovem la distància respecte al punt d'origen (spawnPoint)
        Vector3 toAnchor = anchorPoint - transform.position;
        float distance = toAnchor.magnitude;

        // 3. Si s'acosta o supera el límit del radi, sumem una força progressiva de retorn
        if (distance > maxRadius * 0.75f)
        {
            // Com més fora estigui, més fort l'empeny cap a dins (interpolació suau)
            float urgency = Mathf.Clamp01((distance - maxRadius * 0.75f) / (maxRadius * 0.25f));
            Vector3 returnForce = Seek(anchorPoint) * (returnWeight * urgency);
            return wanderForce + returnForce;
        }

        return wanderForce;
    }

    // Integració final de forces
    public void ApplySteering(Vector3 totalForce, bool lockYAxis = true)
    {
        if (lockYAxis) totalForce.y = 0f;

        _velocity = Vector3.ClampMagnitude(_velocity + totalForce * Time.deltaTime, maxSpeed);
        //transform.position += _velocity * Time.deltaTime;
        if (_controller != null)
            _controller.Move(_velocity * Time.deltaTime);
        else
            transform.position += _velocity * Time.deltaTime;

        if (_velocity.sqrMagnitude > 0.01f)
            transform.forward = Vector3.Slerp(transform.forward, _velocity.normalized, Time.deltaTime * 10f);
    }
}