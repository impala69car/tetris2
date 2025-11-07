using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;

[RequireComponent(typeof(Canvas))]
public class CutsceneCreator : MonoBehaviour
{
    [SerializeField] private Image frameImage;
    [SerializeField] private float fadeSpeed = 1.5f;
    [SerializeField] private GameObject textPrefab;
    [SerializeField] private Text npcText; // Текст из NpcEvents

    private List<CutsceneFrame> frames = new List<CutsceneFrame>();
    private int currentFrame = 0;

    void Start()
    {
        // Проверка для WebGL
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            Debug.Log("CutsceneCreator running in WebGL mode");
        }
    }

    // Загрузка катсцены из JSON (работает в WebGL)
    public void LoadCutscene(string jsonFileName)
    {
        StartCoroutine(LoadCutsceneRoutine(jsonFileName));
    }

    private IEnumerator LoadCutsceneRoutine(string fileName)
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName + ".json");

        // Для WebGL используем UnityWebRequest
        var request = UnityEngine.Networking.UnityWebRequest.Get(path);
        yield return request.SendWebRequest();

        if (request.isNetworkError || request.isHttpError)
        {
            Debug.LogError($"Failed to load cutscene: {request.error}");
        }
        else
        {
            string json = request.downloadHandler.text;
            CutsceneData data = JsonUtility.FromJson<CutsceneData>(json);
            LoadFrames(data.frames);
            ShowFrame(0); // Показать первый кадр
        }
    }

    private void LoadFrames(CutsceneFrame[] frameData)
    {
        frames.Clear();
        foreach (var frame in frameData)
        {
            frames.Add(frame);
        }
    }

    private void ShowFrame(int index)
    {
        if (index < 0 || index >= frames.Count) return;

        CutsceneFrame frame = frames[index];
        frameImage.sprite = Resources.Load<Sprite>(frame.imagePath);
        frameImage.color = new Color(1, 1, 1, 0); // Начальная прозрачность

        // Плавное появление (анимация)
        StartCoroutine(FadeInFrame());

        // Если есть NPC-текст, используем его
        if (npcText != null && !string.IsNullOrEmpty(frame.text))
        {
            npcText.text = frame.text;
            npcText.gameObject.SetActive(true);
            StartCoroutine(HideTextAfterDelay(3f)); // Скрыть через 3 секунды
        }
    }

    private IEnumerator FadeInFrame()
    {
        float alpha = 0;
        while (alpha < 1)
        {
            alpha += Time.deltaTime * fadeSpeed;
            frameImage.color = new Color(1, 1, 1, alpha);
            yield return null;
        }
    }

    private IEnumerator HideTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (npcText != null)
        {
            npcText.gameObject.SetActive(false);
        }
    }

    // Навигация
    public void NextFrame() => ShowFrame(++currentFrame);
    public void PrevFrame() => ShowFrame(--currentFrame);
}

[Serializable]
public class CutsceneFrame
{
    public string imagePath; // Путь в папке Resources
    public string text;      // Текст для NPC
}