using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject menuPanel;

    // Открыть меню
    public void OpenMenu()
    {
        menuPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Закрыть меню
    public void CloseMenu()
    {
        menuPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    // Перезапуск уровня
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Переход в меню уровней
    public void GoToLevels()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("main menu");
    }
}