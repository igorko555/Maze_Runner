using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseMenuManager : MonoBehaviour
{
    [Header("UI Панелі")]
    public GameObject pauseMenuPanel;

    [Header("Налаштування Звуку")]
    public TextMeshProUGUI audioButtonText;

    // --- НОВА ФУНКЦІЯ: Глобальний сигнал для інших скриптів ---
    // Тепер будь-який скрипт (ліхтарик, рух) може перевірити PauseMenuManager.IsGamePaused
    public static bool IsGamePaused = false; 

    void Start()
    {
        // Повертаємо час у норму при старті рівня
        Time.timeScale = 1f;
        IsGamePaused = false; 
        
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        UpdateAudioButtonText();
        
        // Ховаємо мишку, щоб вона не заважала грати
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Пауза на кнопку Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsGamePaused) Resume();
            else Pause();
        }
    }

    // --- ВСІ ТВОЇ СТАРІ ФУНКЦІЇ (ПОВНІСТЮ ЗБЕРЕЖЕНІ) ---

    public void Pause()
    {
        IsGamePaused = true; 
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f; // Завмирає світ

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        IsGamePaused = false; 
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f; // Світ знову рухається

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Restart()
    {
        IsGamePaused = false; 
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitToMenu()
    {
        IsGamePaused = false;
        Time.timeScale = 1f;
        // Тут стоїть твоя назва сцени
        SceneManager.LoadScene("SampleScene"); 
    }

    public void ToggleAudio()
    {
        if (PersistentAudio.instance != null)
        {
            PersistentAudio.instance.ToggleMute();
            UpdateAudioButtonText();
        }
    }

    void UpdateAudioButtonText()
    {
        if (audioButtonText == null) return;
        
        bool isMuted = PersistentAudio.instance != null && PersistentAudio.instance.IsMuted();
        audioButtonText.text = isMuted ? "Sound: OFF" : "Sound: ON";
    }
}