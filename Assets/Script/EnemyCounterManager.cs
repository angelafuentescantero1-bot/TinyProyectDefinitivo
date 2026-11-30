using UnityEngine;
using TMPro;

public class EnemyCounterManager : MonoBehaviour
{
    public static EnemyCounterManager Instance;

    [SerializeField] TMP_Text enemyCounterText;

    private int enemiesKilled = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateCounter();
    }

    public void AddEnemyKilled()
    {
        enemiesKilled++;
        UpdateCounter();
    }

    public void UpdateCounter()
    {
        enemyCounterText.text = enemiesKilled.ToString();
    }
}
