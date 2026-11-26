using UnityEngine;
using TMPro;

[RequireComponent(typeof(FieldOfViewSensor))]
public class GuardAlertController : MonoBehaviour, IHearable
{
    [Header("Referències UI")]
    public TextMeshProUGUI alertText;
    public Transform canvasTransform;

    [Header("Temps d'Alerta")]
    public float suspiciousDuration = 3f;

    private FieldOfViewSensor fovSensor;
    private float suspiciousTimer;
    private bool wasSeeingPlayer;
    private Camera mainCam;

    private void Awake()
    {
        fovSensor = GetComponent<FieldOfViewSensor>();
        mainCam = Camera.main;
    }

    private void Update()
    {
        UpdateAlertState();
        BillboardCanvas();
    }

    private void UpdateAlertState()
    {
        // Estat 1: Jugador en línia de visió (! vermell)
        if (fovSensor.VisibleTarget != null)
        {
            wasSeeingPlayer = true;
            suspiciousTimer = suspiciousDuration;
            SetIndicator("!", Color.red);
            return;
        }

        // Transició: Acabem de perdre de vista el jugador
        if (wasSeeingPlayer)
        {
            wasSeeingPlayer = false;
            suspiciousTimer = suspiciousDuration;
        }

        // Estat 2: Sospita per soroll o pèrdua visual (? groc)
        if (suspiciousTimer > 0f)
        {
            suspiciousTimer -= Time.deltaTime;
            SetIndicator("?", Color.yellow);
        }
        else
        {
            // Estat 3: Sense alerta
            SetIndicator("", Color.white);
        }
    }

    // Mètode de la interfície IHearable
    public void OnSoundHeard(Vector3 origin)
    {
        // Només activem el "?" groc si no estem veient ja el jugador en vermell
        if (fovSensor.VisibleTarget == null)
        {
            suspiciousTimer = suspiciousDuration;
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