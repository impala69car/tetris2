using UnityEngine;
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveHighScore(int score, int level, int pieces, int lines, float time)
    {
        int currentHighScore = PlayerPrefs.GetInt("HighScore", 0);

        if (score > currentHighScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.SetInt("HighScoreLevel", level);
            PlayerPrefs.SetInt("HighScorePieces", pieces);
            PlayerPrefs.SetInt("HighScoreLines", lines);
            PlayerPrefs.SetFloat("HighScoreTime", time);
            PlayerPrefs.Save();
        }
    }

    public (int score, int level, int pieces, int lines, float time) LoadHighScore()
    {
        return (
            PlayerPrefs.GetInt("HighScore", 0),
            PlayerPrefs.GetInt("HighScoreLevel", 0),
            PlayerPrefs.GetInt("HighScorePieces", 0),
            PlayerPrefs.GetInt("HighScoreLines", 0),
            PlayerPrefs.GetFloat("HighScoreTime", 0)
        );
    }
}