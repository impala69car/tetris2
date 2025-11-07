using UnityEngine;
using UnityEngine.UI;
public class SpeedUI : MonoBehaviour
{
    [SerializeField] private Text speedLevelText;
    [SerializeField]
    private Text speedLevelText2;
    [SerializeField] private Text piecesCountText;
    [SerializeField] private Text piecesCountText2;
    [SerializeField]
    private Text piecesCountText4;
    [SerializeField]
    private Text piecesCountText3;
    //public Slider progressSlider;

    [SerializeField] private BoardPC boardPC;
    [SerializeField] private Board board;

    private void Update()
    {
        if (boardPC == null) return;

        // Текущий уровень
        var currentLevel = boardPC.speedLevels[boardPC.currentSpeedLevel];

        // Следующий уровень
        int nextLevelIndex = boardPC.currentSpeedLevel + 1;
        int nextLevelPieces = nextLevelIndex < boardPC.speedLevels.Length ?
            boardPC.speedLevels[nextLevelIndex].minPiecesForLevel : boardPC.totalPiecesPlaced;

        speedLevelText.text = $" {currentLevel.name}";
        speedLevelText2.text = $" {board.sp25()} ф. мин";
        
        piecesCountText.text = $"линии: {boardPC.retLines()}";
        piecesCountText2.text = $"линии: {board.retLines()}";
        piecesCountText3.text = $"сл. ф.: {boardPC.GetTetrominoData().tetromino.ToString()}";
        piecesCountText4.text = $"сл. ф.: {board.GetTetrominoData().tetromino.ToString()}";

        // Прогресс до следующего уровня
        if (nextLevelIndex < boardPC.speedLevels.Length)
        {
            int currentRequirement = currentLevel.minPiecesForLevel;
            int nextRequirement = boardPC.speedLevels[nextLevelIndex].minPiecesForLevel;
            float progress = (float)(boardPC.totalPiecesPlaced - currentRequirement) / (nextRequirement - currentRequirement);
            //progressSlider.value = Mathf.Clamp01(progress);
        }
        else
        {
            //progressSlider.value = 1f;
        }
    }
}