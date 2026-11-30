using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    [SerializeField] Transform cameraRig;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (cameraRig == null)
            return;

        Vector3 direction = cameraRig.forward;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            if (rb != null)
            {
                rb.MoveRotation(targetRotation);
            }
            else
            {
                transform.rotation = targetRotation;
            }
        }
    }
}
