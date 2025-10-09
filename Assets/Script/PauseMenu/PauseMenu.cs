using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject menuPanel;

    private void Start()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("PauseMenu : apusePanel or menuPanel is null");
        }
    }

    public void OpenMenu()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
            Time.timeScale = 0f;
        }
        else
        {
            Debug.LogError("PauseMenu : apusePanel or menuPanel is null");
        }
    }

    public void CloseMenu()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(true);
            Time.timeScale = 1.0f;
        }
        else
        {
            Debug.LogError("PauseMenu : apusePanel or menuPanel is null");
        }
    }

    /// <summary>
    /// ホームシーンへ戻る
    /// </summary>
    public void GoToHome()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("TitleScene");
    }
}
