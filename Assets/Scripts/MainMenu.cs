using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        // Завантажує наступну сцену за списком
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ExitGame()
    {
        // Вихід із програми
        Debug.Log("Вихід із гри..."); 
        Application.Quit();
    }
}