using UnityEngine;
using TMPro;

public class FinalDoor : MonoBehaviour
{
    [Header("Energía necesaria")]
    [SerializeField] int requiredEnergies = 10;
    [SerializeField] GameObject lockedMessageText;
    [SerializeField] float messageDuration = 3f;

    [Header("Victoria")]
    [SerializeField] TMP_Text winText;

    void Start()
    {
        if (lockedMessageText != null)
            lockedMessageText.SetActive(false);

        if (winText != null)
            winText.gameObject.SetActive(false);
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

            Win();
        }
        else
        {
            ShowLockedMessage();
        }
    }

    void Win()
    {
        if (lockedMessageText != null)
            lockedMessageText.SetActive(false);

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = "WIN!";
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
