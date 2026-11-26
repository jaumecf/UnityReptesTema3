using UnityEngine;

public class NoiseEmitter : MonoBehaviour
{
    [Header("Configuració de Soroll")]
    public float runNoiseRadius = 8f;
    public float stoneNoiseRadius = 12f;
    public LayerMask guardMask; // Assigna-hi la capa del Guàrdia

    private float noiseCooldown = 0.5f;
    private float nextNoiseTime;

    private void Update()
    {
        // Soroll en córrer (Shift) amb un petit cooldown per no saturar
        if (Input.GetKey(KeyCode.LeftShift) && Time.time >= nextNoiseTime)
        {
            EmitNoise(transform.position, runNoiseRadius);
            nextNoiseTime = Time.time + noiseCooldown;
        }

        // Simular llançament de pedra (tecla E) 4 metres davant del jugador
        if (Input.GetKeyDown(KeyCode.E))
        {
            Vector3 impactPoint = transform.position + transform.forward * 4f;
            EmitNoise(impactPoint, stoneNoiseRadius);
        }
    }

    public void EmitNoise(Vector3 origin, float radius)
    {
        Collider[] listeners = Physics.OverlapSphere(origin, radius, guardMask);

        foreach (Collider col in listeners)
        {
            // Busquem qualsevol component que implementi IHearable
            if (col.TryGetComponent<IHearable>(out IHearable hearable))
            {
                hearable.OnSoundHeard(origin);
            }
        }
    }

    // Dibuixem el radi de soroll en córrer per depurar
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, runNoiseRadius);
    }
}