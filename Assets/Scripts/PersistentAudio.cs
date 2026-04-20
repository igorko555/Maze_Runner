using UnityEngine;

public class PersistentAudio : MonoBehaviour
{
    public static PersistentAudio instance; // Дозволяє звертатися до музики звідусіль
    private AudioSource audioSource;

    private void Awake()
    {
        // Перевірка, щоб не було двох копій музики
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject); // Видаляємо дублікат, якщо він з'явився
        }
    }

    // Функція для перемикання звуку (вкл/викл)
    public void ToggleMute()
    {
        audioSource.mute = !audioSource.mute;
    }

    // Функція, щоб дізнатися, чи вимкнено звук зараз
    public bool IsMuted()
    {
        return audioSource.mute;
    }
}