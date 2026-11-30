using UnityEngine;

public class RocketEnemy : MonoBehaviour
{
    Rigidbody _rigidbody;

    [SerializeField] float _speed = 20f;
    [SerializeField] float _lifeTime = 5f;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        Debug.Log("EL SCRIPT ROCKET ENEMY ESTÁ FUNCIONANDO");
        
        _rigidbody.linearVelocity = transform.forward * _speed;

        Destroy(gameObject, _lifeTime);
    }

    
    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {

            PlayerHealth1 player = other.GetComponentInParent<PlayerHealth1>();

            if (player != null)
            {
                player.TakeDamage(10);
            }

            Destroy(gameObject);
        }
        if (other.CompareTag("Wall"))
        {

            Destroy(gameObject);
        }
    }

}

