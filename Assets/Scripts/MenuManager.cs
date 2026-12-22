using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject buttons;
    public GameObject howToPlay;
    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void HowToPlay()
    {
        buttons.SetActive(false);
        howToPlay.SetActive(true);
    }
    public void ExitHowToPlay()
    {
        buttons.SetActive(true);
        howToPlay.SetActive(false);
    }
    public void ToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void Quit()
    {
        if (Application.isEditor)
        {
            UnityEditor.EditorApplication.isPlaying = false;
        }
        else
        {
            Application.Quit();
        }
    }
}
