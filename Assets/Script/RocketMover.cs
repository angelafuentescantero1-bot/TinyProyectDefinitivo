
using UnityEngine;

public class RocketMover : MonoBehaviour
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
        _rigidbody.linearVelocity = transform.forward * _speed;

        Destroy(gameObject, _lifeTime);
    }

    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(25);
            }

            Destroy(gameObject);
        }
    }

}
