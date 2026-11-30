using UnityEngine;
using TMPro;

public class FinalDoor : MonoBehaviour
{
    [Header("Energía necesaria")]
    [SerializeField] int requiredEnergies = 10;
    [SerializeField] GameObject lockedMessageText;
    [SerializeField] float messageDuration = 3f;

    [Header("Victoria")]
    [SerializeField] bool isFinalGate = false;
    [SerializeField] GameObject winPanel;
    [SerializeField] TMP_Text winText;

    void Start()
    {
        if (lockedMessageText != null)
            lockedMessageText.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (GameSceneManager.Instance == null)
        {
            Debug.LogError("Falta GameSceneManager en la escena");
            return;
        }

        int energiesInThisLevel =
            GameSceneManager.Instance.score - GameSceneManager.Instance.save_score;

        if (energiesInThisLevel >= requiredEnergies)
        {
            ScoreBoardManager scoreBoardManager =
                FindAnyObjectByType<ScoreBoardManager>();

            if (scoreBoardManager != null)
                scoreBoardManager.SaveScore();

            if (isFinalGate)
            {
                Win(GameSceneManager.Instance.robotsEliminated);
            }
            else
            {
                PlayerCollisionManager playerCollisionManager =
                    FindAnyObjectByType<PlayerCollisionManager>();

                if (playerCollisionManager != null)
                    playerCollisionManager.LoadNextLevel();
            }
        }
        else
        {
            ShowLockedMessage();
        }
    }

    void Win(int robotsEliminated)
    {
        if (winPanel != null)
            winPanel.SetActive(true);

        if (winText != null)
        {
            winText.text =
                "WIN!\n\n" +
                "Enemigos eliminados: " + robotsEliminated;
        }

        Time.timeScale = 0f;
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
            lockedMessageText.SetActive(false);
    }
}