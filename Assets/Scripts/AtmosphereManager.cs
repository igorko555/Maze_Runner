using UnityEngine;

public class AtmosphereManager : MonoBehaviour
{
    [Header("Налаштування Туману")]
    public Color fogColor = new Color(0, 0, 0); // Повна темрява
    public float fogStart = 2f;
    public float fogEnd = 15f;

    [Header("Налаштування Світла")]
    public float ambientIntensity = 0.1f; 

    void Start()
    {
        ApplyHorrorAtmosphere();
    }

    void ApplyHorrorAtmosphere()
    {
        // 1. Налаштовуємо Туман
        RenderSettings.fog = true;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = fogStart; 
        RenderSettings.fogEndDistance = fogEnd;

        // 2. Налаштовуємо загальне світло
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = fogColor; 
        RenderSettings.ambientIntensity = ambientIntensity;

        // 3. АВТОМАТИЧНО РОБИМО НЕБО ЧОРНИМ (Для Камери)
        Camera mainCam = Camera.main; // Шукаємо головну камеру гравця
        if (mainCam != null)
        {
            mainCam.clearFlags = CameraClearFlags.SolidColor; // Кажемо камері: "Не малюй небо"
            mainCam.backgroundColor = fogColor; // Кажемо камері: "Малюй замість неба наш колір туману"
            Debug.Log("Атмосфера: Небо камери стало чорним.");
        }

        // 4. Шукаємо та вимикаємо "Сонце"
        Light sun = GameObject.FindFirstObjectByType<Light>();
        if (sun != null && sun.type == LightType.Directional)
        {
            sun.enabled = false; 
            Debug.Log("Атмосфера: Сонце вимкнено.");
        }
    }
}