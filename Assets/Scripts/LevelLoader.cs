using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    // Ця функція ПРИЙМАЄ назву сцени як текст (string)
    public void OpenLevel(string sceneName)
    {
        // Ми кажемо Unity: "Завантаж сцену, назву якої я вписав у кнопці"
        SceneManager.LoadScene(sceneName);
        
        // Обов'язково повертаємо час до нормального (якщо раніше була пауза)
        Time.timeScale = 1f; 
    }

    // Додаткова функція для виходу
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Гра закрита");
    }
}