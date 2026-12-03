using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Velocitats")]
    public float walkSpeed = 4f;
    public float runSpeed = 8f;
    public float rotationSpeed = 10f;

    [Header("Gravetat")]
    public float gravity = -9.81f;

    // Propietat pública perquè el guàrdia pugui llegir la velocitat actual per al Pursuit
    public Vector3 CurrentVelocity { get; private set; }
    
    private CharacterController controller;
    private Vector3 velocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Move();
        ApplyGravity();
    }

    private void Move()
    {
        // Llegim l'entrada horitzontal (A/D o Fletxes) i vertical (W/S o Fletxes)
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            // Triem velocitat segons si prem Shift (córrer) o no (caminar)
            float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
            
            // Guardem el vector de velocitat horitzontal real del jugador
            CurrentVelocity = direction * currentSpeed;

            // Movem el jugador
            controller.Move(direction * currentSpeed * Time.deltaTime);

            // Rotem suaument el jugador cap a la direcció on camina
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }else
        {
            // Si el jugador està aturat, la seva velocitat és zero
            CurrentVelocity = Vector3.zero;
        }
    }

    private void ApplyGravity()
    {
        // Mantenim el jugador enganxat a terra
        if (controller.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}