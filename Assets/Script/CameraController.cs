
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float sensitivity = 0.15f;
    [SerializeField] float height = 3f;

    float rotationX;
    float rotationY = 15f;

    void LateUpdate()
    {
        if (player == null || Mouse.current == null)
            return;

        Vector2 mouse = Mouse.current.delta.ReadValue();

        rotationX += mouse.x * sensitivity;
        rotationY -= mouse.y * sensitivity;

        rotationY = Mathf.Clamp(rotationY, -25f, 60f);

        // La cámara sigue la posición del jugador
        transform.position = player.position + Vector3.up * height;

        // La cámara gira con el ratón
        transform.rotation = Quaternion.Euler(
            rotationY,
            rotationX,
            0
        );
    }
}


