using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro; // Потрібно для TextMeshPro

public class MazeExit : MonoBehaviour
{
    [Header("Налаштування Фінішу")]
    [Tooltip("Точна назва сцени вибору рівнів")]
    public string levelSelectionSceneName = "LevelSelection";
    [Tooltip("Скільки секунд гравець бачить екран перемоги перед виходом")]
    public float winScreenDuration = 3.0f; // ЗМІНЕНО НА 3 СЕКУНДИ

    [Header("UI Тексти")]
    [Tooltip("Текст 'Find the key', який з'являється на початку")]
    public TextMeshProUGUI objectiveText;
    [Tooltip("Текст 'Congratulations', який з'являється в кінці")]
    public TextMeshProUGUI winText;

    [Header("Налаштування анімації стартового тексту")]
    [Tooltip("Скільки секунд текст світиться яскраво перед тим, як почати зникати")]
    public float timeBeforeFade = 2.0f;
    [Tooltip("Скільки секунд триває саме плавне зникнення")]
    public float fadeDuration = 2.0f;

    private bool isFinished = false;

    void Start()
    {
        // 1. Ховаємо текст перемоги на самому початку
        if (winText != null) 
            winText.gameObject.SetActive(false);
        
        // 2. Показуємо ціль гравцю і запускаємо плавне зникнення
        if (objectiveText != null)
        {
            objectiveText.gameObject.SetActive(true);
            
            // Переконуємось, що текст повністю непрозорий на старті
            Color startColor = objectiveText.color;
            startColor.a = 1f;
            objectiveText.color = startColor;

            StartCoroutine(FadeOutObjectiveText());
        }
    }

    // --- НОВА КОРУТИНА ДЛЯ ПЛАВНОГО ЗНИКНЕННЯ ---
    IEnumerator FadeOutObjectiveText()
    {
        // 1. Чекаємо кілька секунд, поки текст світиться повністю (наприклад, 2 секунди)
        yield return new WaitForSeconds(timeBeforeFade); 

        // 2. Починаємо плавно робити його прозорим
        if (objectiveText != null) 
        {
            Color originalColor = objectiveText.color;
            float elapsedTime = 0f;

            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                
                // Вираховуємо нову прозорість (від 1 до 0)
                float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
                
                // Застосовуємо нову прозорість, не чіпаючи сам колір (твій BDC3C7 залишиться)
                objectiveText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
                
                yield return null; // Чекаємо наступного кадру
            }

            // Коли повністю зник - вимикаємо об'єкт для оптимізації
            objectiveText.gameObject.SetActive(false);
        }
    }

    // Ця функція спрацьовує, коли гравець заходить у зону ключа
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isFinished)
        {
            StartCoroutine(FinishLevelRoutine(other.gameObject));
        }
    }

    // Корутина перемоги: зупиняє гравця, показує текст, чекає 3 секунди і виходить
    IEnumerator FinishLevelRoutine(GameObject player)
    {
        isFinished = true; // Блокуємо повторне спрацьовування
        Debug.Log("✅ Ключ підібрано! Запускаю екран перемоги на 3 секунди...");

        // 1. Заморожуємо гравця
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        MonoBehaviour mouseLook = player.GetComponent("PlayerMovement") as MonoBehaviour; 
        if (mouseLook != null) mouseLook.enabled = false;

        // 2. Ховаємо модель ключа (ніби ми його підібрали)
        MeshRenderer keyMesh = GetComponent<MeshRenderer>();
        if (keyMesh != null) keyMesh.enabled = false;

        // 3. Показуємо текст перемоги
        if (winText != null) 
        {
            winText.gameObject.SetActive(true);
        }

        // 4. Чекаємо вказаний час (тепер це рівно 3 секунди)
        yield return new WaitForSeconds(winScreenDuration);

        // --- МАГІЯ РОЗБЛОКУВАННЯ МИШКИ ---
        Cursor.lockState = CursorLockMode.None; // Знімаємо блок з мишки
        Cursor.visible = true;                  // Робимо курсор видимим
        // ---------------------------------

        // 5. Завантажуємо сцену меню
        if (!string.IsNullOrEmpty(levelSelectionSceneName))
        {
            SceneManager.LoadScene(levelSelectionSceneName);
        }
        else
        {
            Debug.LogError("❌ Помилка: В інспекторі ключа не вказана назва сцени!");
        }
    }
}