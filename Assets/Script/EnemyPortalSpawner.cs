using UnityEngine;
using System.Collections;

public class EnemyPortalSpawner : MonoBehaviour
{

    [SerializeField] GameObject _enemyPrefab;

    [SerializeField] Transform _spawnPoint;

    [SerializeField] float _spawnRate = 3f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_spawnRate);

            Instantiate(
                _enemyPrefab,
                _spawnPoint.position,
                _spawnPoint.rotation
            );
        }
    }
}