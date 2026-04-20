using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    // Використовуємо правильний клас - GameObject
    [Header("Налаштування")]
    public GameObject flashlightLightSource; 

    private bool isOn = true; // За замовчуванням ліхтарик увімкнений

    void Start()
    {
        // При старті гри переконуємося, що світло відповідає змінній isOn
        UpdateFlashlightState();
    }

    void Update()
    {

        if (PauseMenuManager.IsGamePaused) return;
        // Перевіряємо натискання Лівої Кнопки Миші (0)
        if (Input.GetMouseButtonDown(0)) 
        {
            ToggleFlashlight();
        }
    }

    void ToggleFlashlight()
    {
        isOn = !isOn; // Міняємо стан на протилежний
        UpdateFlashlightState();
    }

    void UpdateFlashlightState()
    {
        if (flashlightLightSource != null)
        {
            // Вмикаємо/вимикаємо сам об'єкт світла
            flashlightLightSource.SetActive(isOn); 
            Debug.Log("Ліхтарик: " + (isOn ? "Увімкнено" : "Вимкнено"));
        }
    }
}