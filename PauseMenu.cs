using UnityEngine;
using UnityEngine.UIElements;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuPanel;

    private void Awake()
    {
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("PauseMenu: pauseMenuPanel is not assigned!");
        }
    }

    void Update()
    {
        if (pauseMenuPanel == null)
        {
            Debug.LogError("PauseMenu: pauseMenuPanel is null! Please assign it in the Inspector.");
            return;
        }

        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.CurrentState == GameManager.GameState.Paused)
            {
                pauseMenuPanel.SetActive(true);
                Debug.Log("Showing pause menu panel");
            }
            else if (GameManager.Instance.CurrentState != GameManager.GameState.Paused)
            {
                pauseMenuPanel.SetActive(false);
            }
        }
    }
}
