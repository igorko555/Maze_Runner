using UnityEngine;

public class MultiScareManager : MonoBehaviour
{
    [Header("Налаштування мапи (мають збігатися з MazeGenerator)")]
    public Texture2D mazeMap;
    public float wallSize = 0.3f; // Має бути як у MazeGenerator

    [Header("Префаби скрімерів")]
    [Tooltip("Жовтий піксель (255, 253, 85) - Монстр")]
    public GameObject yellowScarePrefab;
    [Tooltip("Блакитний піксель (159, 252, 253) - Звук")]
    public GameObject cyanScarePrefab;
    [Tooltip("Синій піксель (50, 130, 246) - Глюк")]
    public GameObject blueScarePrefab;

    void Start()
    {
        if (mazeMap == null) return;
        ScanMapForScares();
    }

    void ScanMapForScares()
    {
        for (int x = 0; x < mazeMap.width; x++)
        {
            for (int y = 0; y < mazeMap.height; y++)
            {
                // Отримуємо Color32 для точного порівняння каналів
                Color32 pixelColor = mazeMap.GetPixel(x, y);

                // 1. Жовтий (Монстр)
                if (pixelColor.r > 240 && pixelColor.g > 240 && pixelColor.b < 100)
                {
                    SpawnScare(x, y, yellowScarePrefab);
                }
                // 2. Блакитний (Звук)
                else if (pixelColor.r < 180 && pixelColor.g > 240 && pixelColor.b > 240)
                {
                    SpawnScare(x, y, cyanScarePrefab);
                }
                // 3. Синій (Глюк)
                else if (pixelColor.r < 100 && pixelColor.g < 150 && pixelColor.b > 200)
                {
                    SpawnScare(x, y, blueScarePrefab);
                }
            }
        }
    }

    void SpawnScare(int x, int y, GameObject prefab)
    {
        if (prefab == null) return;
        
        // Розраховуємо позицію точно як у лабіринті
        // 0.5f - це висота тригера
        Vector3 pos = new Vector3(x * wallSize, 0.5f, y * wallSize);
        GameObject scare = Instantiate(prefab, pos, Quaternion.identity);
        scare.transform.parent = this.transform; // Щоб не смітити в ієрархії
    }
}