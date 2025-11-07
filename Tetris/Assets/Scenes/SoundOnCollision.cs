using UnityEngine;

public class SoundOnCollision : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // Получаем компонент AudioSource
        audioSource = GetComponent<AudioSource>();

        // Если компонент не найден, добавляем его
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    // Для обычных столкновений (с физикой)
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
        }
    }

    // Для триггерных столкновений
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            audioSource.Play();
            FindObjectOfType<GameMode>().loadStartPosition();
        }
    }
}