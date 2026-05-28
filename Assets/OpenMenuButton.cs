using UnityEngine;

public class OpenMenuButton : MonoBehaviour
{
    public GameObject menuPanel;

    private void OnMouseDown()
    {
        menuPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}