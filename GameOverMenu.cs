using UnityEngine;

public class GameOverMenu : MonoBehaviour
{
    public GameObject gameOverMenuPanel;

    private void Awake()
    {
        if (gameOverMenuPanel != null)
        {
            gameOverMenuPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("gameOverMenu: gameOverMenu is not assigned!");
        }
    }

    void Update()
    {
        if (gameOverMenuPanel == null)
        {
            Debug.LogError("gameOverMenu: gameOverMenu is null! Please assign it in the Inspector.");
            return;
        }

        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.CurrentState == GameManager.GameState.GameOver)
            {
                gameOverMenuPanel.SetActive(true);
                Debug.Log("Showing gameeOverMenu panel");
            }
            else if (GameManager.Instance.CurrentState != GameManager.GameState.GameOver)
            {
                gameOverMenuPanel.SetActive(false);
            }
        }
    }
}
