using UnityEngine;
using System.Collections;

public class Jumpscare3D : MonoBehaviour
{
    [Header("Налаштування скрімера")]
    [Tooltip("3D модель монстра")]
    public GameObject scareObject;  
    public AudioClip screamSound;    
    public float scareDuration = 2.5f; 
    public float shakeIntensity = 0.15f;
    
    [Header("Позиція появи")]
    public float spawnDistance = 2.0f;
    public float heightOffset = -1.1f;
    [Tooltip("Висота обличчя монстра (щоб камера дивилася точно в очі)")]
    public float monsterFaceHeight = 1.6f;

    private bool triggered = false;
    private AudioSource audioSource;
    private Camera jumpscareCamera;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        if (scareObject != null) scareObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !triggered && Time.timeScale > 0)
        {
            StartCoroutine(PerformScare(other.transform));
        }
    }

    IEnumerator PerformScare(Transform playerTransform)
    {
        triggered = true;
        
        // 1. Ставимо монстра
        if (scareObject != null) 
        {
            Vector3 spawnPos = playerTransform.position + playerTransform.forward * spawnDistance;
            spawnPos.y = playerTransform.position.y + heightOffset; 
            scareObject.transform.position = spawnPos;

            Vector3 targetLookAt = new Vector3(playerTransform.position.x, scareObject.transform.position.y, playerTransform.position.z);
            scareObject.transform.LookAt(targetLookAt);

            scareObject.SetActive(true); 
        }

        if (screamSound) audioSource.PlayOneShot(screamSound);

        // --- ВИРІШЕННЯ ПРОБЛЕМИ З КОНСОЛЛЮ ТА РУХОМ ---
        // Знаходимо твій скрипт PlayerMovement і вимикаємо його на час скрімера
        MonoBehaviour movementScript = playerTransform.GetComponent("PlayerMovement") as MonoBehaviour;
        if (movementScript != null) movementScript.enabled = false;

        // --- КІНЕМАТОГРАФІЧНИЙ ФОКУС: Створюємо тимчасову камеру ---
        Camera mainCam = Camera.main;
        if (mainCam != null && scareObject != null)
        {
            GameObject camObj = new GameObject("JumpscareCamera");
            camObj.tag = "MainCamera"; // Додаємо тег, щоб уникнути NullReference в інших скриптах
            jumpscareCamera = camObj.AddComponent<Camera>();
            jumpscareCamera.CopyFrom(mainCam);
            
            jumpscareCamera.transform.position = mainCam.transform.position;
            Vector3 monsterFacePos = scareObject.transform.position + Vector3.up * monsterFaceHeight;
            jumpscareCamera.transform.LookAt(monsterFacePos);

            mainCam.enabled = false;
            jumpscareCamera.enabled = true;
            
            Light playerLight = mainCam.GetComponentInChildren<Light>();
            if (playerLight != null)
            {
                Light jumpLight = camObj.AddComponent<Light>();
                jumpLight.type = playerLight.type;
                jumpLight.color = playerLight.color;
                jumpLight.intensity = playerLight.intensity;
                jumpLight.range = playerLight.range;
                jumpLight.spotAngle = playerLight.spotAngle;
            }
        }

        // --- ЦИКЛ СКРІМЕРА ---
        float elapsed = 0f;
        Vector3 originalJumpCamPos = jumpscareCamera != null ? jumpscareCamera.transform.position : Vector3.zero;
        
        while (elapsed < scareDuration)
        {
            if (jumpscareCamera != null)
            {
                float x = Random.Range(-1f, 1f) * shakeIntensity;
                float y = Random.Range(-1f, 1f) * shakeIntensity;
                jumpscareCamera.transform.position = originalJumpCamPos + new Vector3(x, y, 0);
            }

            elapsed += Time.deltaTime;
            yield return null; 
        }

        // --- ПОВЕРТАЄМО КОНТРОЛЬ ГРАВЦЮ ---
        if (mainCam != null)
        {
            mainCam.enabled = true; 
        }
        
        if (jumpscareCamera != null)
        {
            Destroy(jumpscareCamera.gameObject); 
        }

        // Вмикаємо скрипт руху назад після завершення скрімера
        if (movementScript != null) movementScript.enabled = true;

        Destroy(gameObject); 
    }
}