
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth1 : MonoBehaviour
{
    [SerializeField] int _maxLives = 10;
    public int _lives;

    [SerializeField] Image[] _livesBar;

    void Start()
    {
        _lives = _maxLives;
        UpdateLivesBar();
    }

    // Quitar un corazon
    public void TakeDamage()
    {
        if (_lives <= 0)
            return;

        _lives--;

        UpdateLivesBar();


        if (_lives <= 0)
        {
            Die();
        }
    }

    // Compatibilidad si otros scripts llaman TakeDamage(20)
    public void TakeDamage(int damage)
    {
        int heartsToLose = Mathf.Max(1, damage / 10);

        for (int i = 0; i < heartsToLose; i++)
        {
            TakeDamage();

            if (_lives <= 0)
                break;
        }
    }

    // Actualizar los corazones de la pantalla
    void UpdateLivesBar()
    {
        for (int i = 0; i < _livesBar.Length; i++)
        {
            _livesBar[i].gameObject.SetActive(i < _lives);
        }
    }

    // Recuperar corazones con botiquines
    public void Heal(int amount)
    {
        int heartsToRecover = amount / 10;

        _lives += heartsToRecover;
        _lives = Mathf.Min(_lives, _maxLives);

        UpdateLivesBar();

    }

    // Muerte del jugador
    void Die()
    {
        Debug.Log("GAME OVER");

        PlayerCollisionManager collisionManager = FindAnyObjectByType<PlayerCollisionManager>();
        if (collisionManager != null)
        {
            collisionManager.GameOver();
        }

        gameObject.SetActive(false);
    }
}
