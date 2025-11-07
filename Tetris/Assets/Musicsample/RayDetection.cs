using UnityEngine;

public class RayDetection : MonoBehaviour
{
    [Header("Настройки луча")]
    public float rayLength = 10f; // Длина луча
    public float detectionAngle = 30f; // Угол обнаружения
    public LayerMask detectionMask; // Какие слои обнаруживать
    public LayerMask obstacleMask; // Какие слои считаются препятствиями

    [Header("Настройки звука")]
    public AudioClip detectionSound;
    public float soundCooldown = 2f; // Задержка между звуками

    private AudioSource audioSource;
    private float lastSoundTime;
    private Transform playerTransform;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Находим игрока по тегу
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        Vector2 directionToPlayer = playerTransform.position - transform.position;
        float angleToPlayer = Vector2.Angle(transform.right, directionToPlayer);

        // Проверяем, находится ли игрок в угле обнаружения
        if (angleToPlayer < detectionAngle * 0.5f)
        {
            // Пускаем луч
            RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                directionToPlayer.normalized,
                rayLength,
                detectionMask
            );

            // Визуализация луча в редакторе
            Debug.DrawRay(transform.position, directionToPlayer.normalized * rayLength, Color.red);

            // Если луч попал в игрока и нет препятствий
            if (hit.collider != null && hit.collider.CompareTag("Player"))
            {
                // Проверяем, нет ли препятствий между нами и игроком
                RaycastHit2D obstacleHit = Physics2D.Raycast(
                    transform.position,
                    directionToPlayer.normalized,
                    Vector2.Distance(transform.position, playerTransform.position),
                    obstacleMask
                );

                if (obstacleHit.collider == null)
                {
                    PlayDetectionSound();
                }
            }
        }
    }

    void PlayDetectionSound()
    {
        // Проверяем кулдаун
        if (Time.time - lastSoundTime > soundCooldown)
        {
            if (detectionSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(detectionSound);
                lastSoundTime = Time.time;
            }
        }
    }
}