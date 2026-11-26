using UnityEngine;

public class FieldOfViewSensor : MonoBehaviour
{
    [Header("Paràmetres de Visió")]
    public float viewRadius = 12f;
    [Range(0, 360)] public float viewAngle = 90f;

    [Header("Màscares de Capes")]
    public LayerMask targetMask;
    public LayerMask obstacleMask;

    public Transform VisibleTarget { get; private set; }
    public Vector3 LastKnownPosition { get; private set; }

    private void Update()
    {
        DetectTargets();
    }

    private void DetectTargets()
    {
        VisibleTarget = null;
        // 1. Filtre de distància
        Collider[] targetsInRadius = Physics.OverlapSphere(transform.position, viewRadius, targetMask);

        foreach (Collider targetCol in targetsInRadius)
        {
            Transform target = targetCol.transform;
            Vector3 dirToTarget = (target.position - transform.position).normalized;

            // 2. Filtre d'angle (Con de visió)
            if (Vector3.Angle(transform.forward, dirToTarget) < viewAngle / 2f)
            {
                float distToTarget = Vector3.Distance(transform.position, target.position);

                // 3. Filtre d'obstacles (Línia de visió directa)
                if (!Physics.Raycast(transform.position, dirToTarget, distToTarget, obstacleMask))
                {
                    VisibleTarget = target;
                    LastKnownPosition = target.position;
                    break;
                }
            }
        }
    }

    // Dibuix de depuració visual a l'Editor de Unity
    private void OnDrawGizmos()
    {
        Gizmos.color = VisibleTarget != null ? Color.red : Color.green;
        Gizmos.DrawWireSphere(transform.position, viewRadius);

        Vector3 leftBoundary = Quaternion.Euler(0, -viewAngle / 2f, 0) * transform.forward * viewRadius;
        Vector3 rightBoundary = Quaternion.Euler(0, viewAngle / 2f, 0) * transform.forward * viewRadius;

        Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary);

        if (VisibleTarget != null)
            Gizmos.DrawLine(transform.position, VisibleTarget.position);
    }
}