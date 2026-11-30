

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Vector2 move;

    [SerializeField] float speed = 6f;

    [SerializeField] float jumpForce = 7f;
    [SerializeField] float fallMultiplier = 2.5f;
    [SerializeField] float groundCheckDistance = 1.1f;

    Rigidbody rb;
    bool jump;
    bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Adapta la distancia del rayo al tamaño real (escala) del personaje
        float escala = transform.localScale.y;
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance * escala);

        if (jump && isGrounded)
        {
            Jump();
        }

        jump = false;
    }

    void FixedUpdate()
    {
        Move();
        ApplyGravity();
    }

    private void Move()
    {
        Vector3 direction = new Vector3(move.x, 0, move.y);
        direction = Vector3.ClampMagnitude(direction, 1f);

        // Respeta paredes y colisiones manteniendo la gravedad vertical
        float escala = transform.localScale.y;
        Vector3 moveWorld = transform.TransformDirection(direction) * (speed * escala * 0.25f);
        rb.linearVelocity = new Vector3(moveWorld.x, rb.linearVelocity.y, moveWorld.z);
    }

    private void Jump()
    {
        float escala = transform.localScale.y;

        // Impulso proporcional a la escala 35x del personaje (ignora la masa)
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * (jumpForce * escala * 0.6f), ForceMode.VelocityChange);
    }

    private void ApplyGravity()
    {
        float escala = transform.localScale.y;

        // Aplica gravedad proporcional a la escala 35x tanto al subir como al bajar
        float multiplicador = escala * 0.5f;
        if (rb.linearVelocity.y < 0)
        {
            multiplicador *= fallMultiplier;
        }

        rb.linearVelocity += Vector3.up * Physics.gravity.y * (multiplicador - 1f) * Time.fixedDeltaTime;
    }

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            jump = true;
        }
    }
}