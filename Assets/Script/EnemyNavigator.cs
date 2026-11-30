using UnityEngine;
using System.Collections;
public class EnemyNavigator : MonoBehaviour
{
    UnityEngine.AI.NavMeshAgent _navMeshAgent;
    PlayerMovement _player;
    public float _fireRate = 2f;
    public GameObject _rocketPrefab;
    public Transform _rocketSpawnPoint;

    void Awake(){
        _navMeshAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _player = FindAnyObjectByType<PlayerMovement>(); //Busca a un jugador (el unico que tiene ese script)
        if (_player) _navMeshAgent.SetDestination(_player.transform.position); // si hay jugador entonces mi agente busca al player
        StartCoroutine(FireRoutine());

    }

    // Update is called once per frame
    void Update()
    {
        if (_player == null)
            return;

        _navMeshAgent.SetDestination(_player.transform.position);

        transform.LookAt(new Vector3(
            _player.transform.position.x,
            transform.position.y,
            _player.transform.position.z
        ));
        
    }
    IEnumerator FireRoutine(){
        while (_player)
        {
            yield return new WaitForSeconds(_fireRate);
            RocketEnemy newProjectile = Instantiate(_rocketPrefab,_rocketSpawnPoint.position, this.transform.rotation).GetComponent<RocketEnemy>();
            newProjectile.transform.LookAt(new Vector3(_player.transform.position.x,this.transform.position.y,_player.transform.position.z));
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player")){
            Destroy(this.gameObject);
        }
        if(other.CompareTag("Wall")){
            Destroy(this.gameObject);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        PlayerHealth1 playerHealth = collision.gameObject.GetComponent<PlayerHealth1>();

        if (playerHealth == null)
        {
            playerHealth = collision.gameObject.GetComponentInParent<PlayerHealth1>();
        }

        if (playerHealth != null)
        {
            Debug.Log("¡El robot ha tocado al jugador!");

            playerHealth.TakeDamage(10);
        }
    }
}