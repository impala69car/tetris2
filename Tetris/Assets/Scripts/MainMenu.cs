using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject mainMenuPanel;
    public GameObject optionsPanel;
    public GameObject creditsPanel;
    public GameObject levelSelectionPanel;

    [Header("Buttons")]
    public Button playButton;
    public Button optionsButton;
    public Button creditsButton;
    public Button quitButton;
    public Button backButton;

    [Header("Level Selection")]
    public Button[] levelButtons;
    public string[] levelSceneNames;

    [Header("Audio")]
    public AudioClip clickSound;
    public AudioClip hoverSound;
    private AudioSource audioSource;

    private void Start()
    {
        // Настройка аудио
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Привязка событий кнопок
        playButton.onClick.AddListener(ShowLevelSelection);
        optionsButton.onClick.AddListener(ShowOptions);
        creditsButton.onClick.AddListener(ShowCredits);
        quitButton.onClick.AddListener(QuitGame);
        backButton.onClick.AddListener(ShowMainMenu);

        // Настройка кнопок уровней
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelIndex = i; // Важно для замыкания
            levelButtons[i].onClick.AddListener(() => LoadLevel(levelIndex));
        }

        // Показать главное меню при старте
        ShowMainMenu();
    }

    public void PlayHoverSound()
    {
        if (hoverSound != null)
        {
            audioSource.PlayOneShot(hoverSound);
        }
    }

    public void PlayClickSound()
    {
        if (clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }

    public void ShowMainMenu()
    {
        PlayClickSound();
        mainMenuPanel.SetActive(true);
        optionsPanel.SetActive(false);
        creditsPanel.SetActive(false);
        levelSelectionPanel.SetActive(false);
    }

    public void ShowLevelSelection()
    {
        PlayClickSound();
        mainMenuPanel.SetActive(false);
        levelSelectionPanel.SetActive(true);

        // Разблокировать доступные уровни (можно сохранять прогресс в PlayerPrefs)
        for (int i = 0; i < levelButtons.Length; i++)
        {
            bool levelUnlocked = PlayerPrefs.GetInt("LevelUnlocked_" + i, i == 0 ? 1 : 0) == 1;
            levelButtons[i].interactable = levelUnlocked;

            // Показать звезды или рейтинг уровня
            int stars = PlayerPrefs.GetInt("LevelStars_" + i, 0);
            // Здесь можно обновить UI для отображения звезд
        }
    }

    public void ShowOptions()
    {
        PlayClickSound();
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void ShowCredits()
    {
        PlayClickSound();
        mainMenuPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void LoadLevel(int levelIndex)
    {
        PlayClickSound();

        if (levelIndex >= 0 && levelIndex < levelSceneNames.Length)
        {
            SceneManager.LoadScene(levelSceneNames[levelIndex]);
        }
        else
        {
            Debug.LogError("Invalid level index: " + levelIndex);
        }
    }

    public void QuitGame()
    {
        PlayClickSound();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Методы для настроек (можно вызвать из UI слайдеров/тогглов)
    public void SetMusicVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        audioSource.volume = volume;
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}