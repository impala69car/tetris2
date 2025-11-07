using UnityEngine;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    [Header("UI Elements")]
    public Text scoreText;
    public Text levelText;
    public Text piecesText;
    public Text timeText;
    public Text ppmText; // Pieces Per Minute
    public Text linesText;

    [Header("References")]
    public BoardPC boardPC;

    private void Update()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (boardPC == null) return;

        int currentPPM = boardPC.gameTime > 0 ?
            Mathf.RoundToInt(boardPC.piecesPlaced / (boardPC.gameTime / 60f)) : 0;

        scoreText.text = $"Score: {boardPC.score}";
        levelText.text = $"Level: {boardPC.currentDifficulty + 1}";
        piecesText.text = $"Pieces: {boardPC.piecesPlaced}";
        timeText.text = $"Time: {Mathf.FloorToInt(boardPC.gameTime / 60)}:{Mathf.FloorToInt(boardPC.gameTime % 60):00}";
        ppmText.text = $"PPM: {currentPPM} / {boardPC.targetPiecesPerMinute}";
        linesText.text = $"Lines: {boardPC.linesCleared}";
    }
}