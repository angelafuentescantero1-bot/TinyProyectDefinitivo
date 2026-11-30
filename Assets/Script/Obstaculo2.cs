using UnityEngine;

public class Obstaculo2 : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 10f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.Sin(Time.time * speed) * distance / 2f;

        transform.position = new Vector3(
            startPosition.x + movement,
            startPosition.y,
            startPosition.z
        );
    }
}

