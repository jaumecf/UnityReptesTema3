using UnityEngine;
using TMPro;

[RequireComponent(typeof(FieldOfViewSensor))]
[RequireComponent(typeof(SteeringAgent))]
public class GuardAlertController : MonoBehaviour, IHearable
{
    [Header("Referències UI")]
    public TextMeshProUGUI alertText;
    public Transform canvasTransform;

    [Header("Temps d'Alerta")]
    public float suspiciousDuration = 3f;
    
    [Header("Velocitats de Moviment")] // [NOU]
    public float patrolSpeed = 2.5f;
    public float investigateSpeed = 4f;
    public float chaseSpeed = 6.5f;

    private SteeringAgent steeringAgent;
    private Vector3 lastInterestPoint;
    private FieldOfViewSensor fovSensor;
    private float suspiciousTimer;
    private bool wasSeeingPlayer;
    private Camera mainCam;
    private Vector3 spawnPoint;

    private void Awake()
    {
        fovSensor = GetComponent<FieldOfViewSensor>();
        steeringAgent = GetComponent<SteeringAgent>();
        mainCam = Camera.main;
        
        spawnPoint = transform.position;
    }

    private void Update()
    {
        UpdateAlertState();
        BillboardCanvas();
    }

    private void UpdateAlertState()
    {
        Vector3 steeringForce = Vector3.zero;
        
        // Estat 1: Jugador en línia de visió (! vermell)
        if (fovSensor.VisibleTarget != null)
        {
            wasSeeingPlayer = true;
            suspiciousTimer = suspiciousDuration;
            SetIndicator("!", Color.red);
            
            //Guardam la darrera posició de l'enemic
            lastInterestPoint = fovSensor.LastKnownPosition;
            
            //Persecució predictiva amb PURSUIT
            steeringAgent.maxSpeed = chaseSpeed;
            Vector3 targetVel = fovSensor.VisibleTarget.TryGetComponent(out PlayerMovement pm) ? pm.CurrentVelocity : Vector3.zero;
            steeringForce = steeringAgent.Pursuit(fovSensor.VisibleTarget, targetVel);
            steeringAgent.ApplySteering(steeringForce);
            return;
        }

        // Transició: Acabem de perdre de vista el jugador
        if (wasSeeingPlayer)
        {
            wasSeeingPlayer = false;
            suspiciousTimer = suspiciousDuration;
            
            //Guardam la darrera posició de l'enemic
            lastInterestPoint = fovSensor.LastKnownPosition;
        }

        // Estat 2: Sospita per soroll o pèrdua visual (? groc)
        if (suspiciousTimer > 0f)
        {
            suspiciousTimer -= Time.deltaTime;
            SetIndicator("?", Color.yellow);
            
            //Investigar una posició amb ARRIVE
            steeringAgent.maxSpeed = investigateSpeed;
            steeringForce = steeringAgent.Arrive(lastInterestPoint);
        }
        else
        {
            // Estat 3: Sense alerta
            SetIndicator("", Color.white);
            
            //Patrullar amb WANDER
            steeringAgent.maxSpeed = patrolSpeed;
            //steeringForce = steeringAgent.Wander();
            //steeringForce = steeringAgent.WanderPerlinNoise();
            steeringForce = steeringAgent.WanderInArea(spawnPoint,5f);
        }
        
        //Aplicam els canvis per a moure en la direcció proporcionada segons l'estat
        steeringAgent.ApplySteering(steeringForce);
    }

    // Mètode de la interfície IHearable
    public void OnSoundHeard(Vector3 origin)
    {
        // Només activem el "?" groc si no estem veient ja el jugador en vermell
        if (fovSensor.VisibleTarget == null)
        {
            suspiciousTimer = suspiciousDuration;
            lastInterestPoint = origin;
            Debug.Log($"Guàrdia ha sentit un soroll a {origin}");
        }
    }

    private void SetIndicator(string symbol, Color color)
    {
        if (alertText == null) return;
        alertText.text = symbol;
        alertText.color = color;
    }

    private void BillboardCanvas()
    {
        if (canvasTransform != null && mainCam != null)
        {
            canvasTransform.LookAt(canvasTransform.position + mainCam.transform.forward);
        }
    }
}