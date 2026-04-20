using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("Основні об'єкти")]
    public Texture2D mazeMap;
    public GameObject wallPrefab;
    public Transform player;
    
    [Tooltip("Перетягни сюди об'єкт Ключа прямо зі сцени")]
    public Transform keyObject; 

    [Header("Налаштування Лабіринту")]
    public float wallSize = 0.3f;
    private float wallHeight = 8.0f;
    [Range(0f, 1f)]
    public float threshold = 0.5f;
    public Material floorMaterial;
    
    [Tooltip("Висота, на якій ключ буде висіти в повітрі")]
    public float keyHeight = 1.2f; 
    
    [Header("Налаштування Текстури")]
    public float textureSizeX = 5f; 
    public float textureSizeY = 8f; 

    void Start()
    {
        if (GameObject.Find("PauseCanvas(Clone)") == null)
        {
            GameObject menuPrefab = Resources.Load<GameObject>("PauseCanvas");
            if (menuPrefab != null) Instantiate(menuPrefab);
        }

        if (mazeMap == null) return;
        GenerateOptimizedMaze();
    }

    void GenerateOptimizedMaze()
    {
        // Очищаємо старі стіни, але НЕ чіпаємо ключ та гравця, якщо вони дочірні
        foreach (Transform child in transform) 
        { 
            if (child == keyObject || child == player) continue;
            Destroy(child.gameObject); 
        }
        
        bool playerPlaced = false;
        bool keyPlaced = false; 
        bool[,] visitedPixels = new bool[mazeMap.width, mazeMap.height];

        // 1. Шукаємо гравця (зелений) та ключ (червоний)
        for (int x = 0; x < mazeMap.width; x++)
        {
            for (int y = 0; y < mazeMap.height; y++)
            {
                Color pixelColor = mazeMap.GetPixel(x, y);
                
                // Телепорт гравця (зелений)
                if (!playerPlaced && player != null && isGreen(pixelColor))
                {
                    TeleportPlayer(new Vector3(x * wallSize, 0, y * wallSize));
                    playerPlaced = true;
                    visitedPixels[x, y] = true; 
                }

                // Телепорт ключа (червоний)
                if (!keyPlaced && keyObject != null && isRed(pixelColor))
                {
                    TeleportKey(new Vector3(x * wallSize, keyHeight, y * wallSize));
                    keyPlaced = true;
                    visitedPixels[x, y] = true; 
                }
            }
        }

        // 2. Будуємо стіни
        for (int y = 0; y < mazeMap.height; y++)
        {
            for (int x = 0; x < mazeMap.width; x++)
            {
                if (visitedPixels[x, y]) continue;

                Color pixelColor = mazeMap.GetPixel(x, y);
                
                if (pixelColor.grayscale < threshold && !isGreen(pixelColor) && !isRed(pixelColor))
                {
                    int lengthX = 1;
                    while (x + lengthX < mazeMap.width)
                    {
                        Color nextX = mazeMap.GetPixel(x + lengthX, y);
                        if (nextX.grayscale < threshold && !isGreen(nextX) && !isRed(nextX) && !visitedPixels[x + lengthX, y]) lengthX++;
                        else break;
                    }

                    int lengthY = 1;
                    while (y + lengthY < mazeMap.height)
                    {
                        Color nextY = mazeMap.GetPixel(x, y + lengthY);
                        if (nextY.grayscale < threshold && !isGreen(nextY) && !isRed(nextY) && !visitedPixels[x, y + lengthY]) lengthY++;
                        else break;
                    }

                    if (lengthX >= lengthY && lengthX > 1)
                    {
                        SpawnStretchedWall(x, y, lengthX, 1);
                        for (int i = 0; i < lengthX; i++) visitedPixels[x + i, y] = true;
                    }
                    else if (lengthY > 1)
                    {
                        SpawnStretchedWall(x, y, 1, lengthY);
                        for (int j = 0; j < lengthY; j++) visitedPixels[x, y + j] = true;
                    }
                    else
                    {
                        SpawnStretchedWall(x, y, 1, 1);
                        visitedPixels[x, y] = true;
                    }
                }
            }
        }
        CreateFloor();
    }

    // --- МЕХАНІЗМ ТЕЛЕПОРТАЦІЇ КЛЮЧА (аналогічно до гравця) ---
    void TeleportKey(Vector3 pos)
    {
        // Якщо на ключі є Rigidbody, вимикаємо фізику на мить телепортації
        Rigidbody rb = keyObject.GetComponent<Rigidbody>();
        if (rb != null) {
            rb.isKinematic = true; // Робимо його нерухомим для фізики
            rb.linearVelocity = Vector3.zero;
        }

        // Встановлюємо позицію
        keyObject.position = pos;

        // Повертаємо фізику, якщо вона була
        if (rb != null) rb.isKinematic = false;
        
        Debug.Log("Ключ телепортовано на: " + pos);
    }

    void TeleportPlayer(Vector3 pos)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.position = new Vector3(pos.x, 1.1f, pos.z);
        if (cc != null) cc.enabled = true;
    }

    void SpawnStretchedWall(int startX, int startY, int sizeX, int sizeY)
    {
        float centerX = (startX + (sizeX - 1) / 2f) * wallSize;
        float centerZ = (startY + (sizeY - 1) / 2f) * wallSize;

        Vector3 wallPos = new Vector3(centerX, wallHeight / 2f, centerZ);
        GameObject newWall = Instantiate(wallPrefab, wallPos, Quaternion.identity);
        newWall.transform.localScale = new Vector3(sizeX * wallSize, wallHeight, sizeY * wallSize);
        newWall.transform.parent = this.transform;
        FixCubeUVs(newWall);
    }

    void FixCubeUVs(GameObject cube)
    {
        MeshFilter meshFilter = cube.GetComponent<MeshFilter>();
        if (meshFilter == null) return;
        Mesh mesh = Instantiate(meshFilter.sharedMesh);
        meshFilter.mesh = mesh;
        Vector2[] uvs = mesh.uv;
        Vector3[] vertices = mesh.vertices;
        Vector3[] normals = mesh.normals;
        Transform t = cube.transform;

        for (int i = 0; i < uvs.Length; i++)
        {
            Vector3 worldPos = t.TransformPoint(vertices[i]);
            Vector3 worldNormal = t.TransformDirection(normals[i]);
            if (Mathf.Abs(worldNormal.x) > 0.5f) uvs[i] = new Vector2(worldPos.z / textureSizeX, worldPos.y / textureSizeY);
            else if (Mathf.Abs(worldNormal.y) > 0.5f) uvs[i] = new Vector2(worldPos.x / textureSizeX, worldPos.z / textureSizeX);
            else if (Mathf.Abs(worldNormal.z) > 0.5f) uvs[i] = new Vector2(worldPos.x / textureSizeX, worldPos.y / textureSizeY);
        }
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
    }

    bool isGreen(Color c) => (c.g > c.r && c.g > c.b && c.g > 0.2f);
    bool isRed(Color c) => (c.r > c.g && c.r > c.b && c.r > 0.4f); // Збільшив чутливість до червоного

    void CreateFloor()
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Maze_Floor";
        float totalWidth = mazeMap.width * wallSize;
        float totalHeight = mazeMap.height * wallSize;
        floor.transform.position = new Vector3((totalWidth / 2f) - (wallSize / 2f), -0.05f, (totalHeight / 2f) - (wallSize / 2f));
        floor.transform.localScale = new Vector3(totalWidth, 0.1f, totalHeight);
        if (floorMaterial != null) floor.GetComponent<Renderer>().material = floorMaterial;
        floor.transform.parent = this.transform;
        FixCubeUVs(floor);
    }
}