using UnityEngine;

public class GateCollisionController : MonoBehaviour
{
    [SerializeField] int requiredEnergies = 5;
    [SerializeField] GameObject lockedMessageText;
    [SerializeField] float messageDuration = 3f;

    void Start()
    {
        if (lockedMessageText != null)
        {
            lockedMessageText.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Algo tocó la puerta: " + other.name + " | Tag: " + other.tag);

        if (other.CompareTag("Player"))
        {
            if (GameSceneManager.Instance == null)
            {
                Debug.LogError("Falta GameSceneManager en la escena");
                return;
            }

            int energiesInThisLevel = GameSceneManager.Instance.score - GameSceneManager.Instance.save_score;
            Debug.Log("Energías recogidas: " + energiesInThisLevel);

            if (energiesInThisLevel >= requiredEnergies)
            {
                PlayerCollisionManager playerCollisionManager = FindAnyObjectByType<PlayerCollisionManager>();
                if (playerCollisionManager != null)
                {
                    ScoreBoardManager scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
                    if (scoreBoardManager != null)
                    {
                        scoreBoardManager.SaveScore();
                    }

                    playerCollisionManager.LoadNextLevel();
                }
            }
            else
            {
                ShowLockedMessage();
            }
        }
    }

    void ShowLockedMessage()
    {
        if (lockedMessageText != null)
        {
            CancelInvoke(nameof(HideLockedMessage));
            lockedMessageText.SetActive(true);
            Invoke(nameof(HideLockedMessage), messageDuration);
        }
    }

    void HideLockedMessage()
    {
        if (lockedMessageText != null)
        {
            lockedMessageText.SetActive(false);
        }
    }
}  


