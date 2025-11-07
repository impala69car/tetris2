using UnityEngine;
using UnityEngine.Tilemaps;

public enum Tetromino
{
    I, J, L, O, S, T, Z
}

[System.Serializable]
public struct TetrominoData
{
    public Tile tile;
    public Tetromino tetromino;
    public Vector2Int[] cellsRotated90; // Поворот на 90°
    public Vector2Int[] cellsRotated180; // Поворот на 180°
    public Vector2Int[] cellsRotated270; // Поворот на 270°
    public Vector2Int[] cells { get; private set; }
    public Vector2Int[,] wallKicks { get; private set; }

    public void Initialize()
    {
        cells = Data.Cells[tetromino];
        wallKicks = Data.WallKicks[tetromino];
        // Инициализация всех вариантов поворота
        cellsRotated90 = new Vector2Int[cells.Length];
        cellsRotated180 = new Vector2Int[cells.Length];
        cellsRotated270 = new Vector2Int[cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            // Поворот на 90° (x, y) → (y, -x)
            cellsRotated90[i] = new Vector2Int(
                cells[i].y,
                -cells[i].x
            );

            // Поворот на 180° (x, y) → (-x, -y)
            cellsRotated180[i] = new Vector2Int(
                -cells[i].x,
                -cells[i].y
            );

            // Поворот на 270° (x, y) → (-y, x)
            cellsRotated270[i] = new Vector2Int(
                -cells[i].y,
                cells[i].x
            );
        }
    }
    public Vector2Int[] GetCellsForRotation(int rotationIndex)
    {
        switch (rotationIndex)
        {
            case 0: return cells; // Оригинальная ориентация
            case 1: return cellsRotated90; // Поворот на 90°
            case 2: return cellsRotated180; // Поворот на 180°
            case 3: return cellsRotated270; // Поворот на 270°
            default: return cells;
        }
    }

}
