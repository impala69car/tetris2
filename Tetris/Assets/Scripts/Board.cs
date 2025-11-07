using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

[DefaultExecutionOrder(-1)]
public class Board : MonoBehaviour
{
    public Tilemap tilemap { get; private set; }
    public Piece activePiece { get; private set; }

    public TetrominoData[] tetrominoes;
    public Vector2Int boardSize = new Vector2Int(10, 20);
    public Vector3Int spawnPosition = new Vector3Int(-1, 8, 0);
    [SerializeField] private BoardPC GetBoardPC; 
    private int randomzapolnenie = 0;
    public int retLines()
    {
        return randomzapolnenie;
    }
    public int sp25()
    {
        return GetComponent<Piece>().sp25();
    }
    public RectInt Bounds
    {
        get
        {
            Vector2Int position = new Vector2Int(-boardSize.x / 2, -boardSize.y / 2);
            return new RectInt(position, boardSize);
        }
    }

    private void Awake()
    {
        setRandom();
        randomzapolnenie = 0;
        tilemap = GetComponentInChildren<Tilemap>();
        activePiece = GetComponentInChildren<Piece>();

        for (int i = 0; i < tetrominoes.Length; i++)
        {
            tetrominoes[i].Initialize();
        }
    }
    //5. Метод для определения "опасной" высоты
    public bool IsTowerDangerouslyHigh(int dangerThreshold)
    {
        int towerHeight = GetTowerHeight();
        RectInt bounds = Bounds;

        // Вычисляем насколько близко к верху поля
        int distanceFromTop = bounds.yMax - towerHeight;

        return distanceFromTop < dangerThreshold;
    }
    public float GetTowerHeightPercentage()
    {
        RectInt bounds = Bounds;
        int towerHeight = GetTowerHeight();
        int totalHeight = bounds.yMax - bounds.yMin;

        return (float)(towerHeight - bounds.yMin) / totalHeight;
    }
    //4. Средняя высота башни
    public float GetAverageTowerHeight()
    {
        int[] heights = GetAllColumnHeights();
        int sum = 0;
        int count = 0;

        foreach (int height in heights)
        {
            sum += height;
            count++;
        }

        return count > 0 ? (float)sum / count : 0f;
    }
    //3. Массив высот всех колонок
    public int[] GetAllColumnHeights()
    {
        RectInt bounds = Bounds;
        int[] heights = new int[boardSize.x];

        for (int x = 0; x < boardSize.x; x++)
        {
            int worldX = x + bounds.xMin;
            heights[x] = GetColumnHeight(worldX);
        }

        return heights;
    }
    //2. Высота конкретной колонки
    public int GetColumnHeight(int columnX)
    {
        RectInt bounds = Bounds;

        // Проверяем что колонка в пределах поля
        if (columnX < bounds.xMin || columnX >= bounds.xMax)
            return bounds.yMin;

        // Ищем самую высокую занятую клетку в колонке (сверху вниз)
        for (int y = bounds.yMax - 1; y >= bounds.yMin; y--)
        {
            Vector3Int pos = new Vector3Int(columnX, y, 0);
            if (tilemap.HasTile(pos))
            {
                return y; // Возвращаем высоту самой верхней занятой клетки
            }
        }

        return bounds.yMin; // Если колонка пустая
    }
    //1. Основной метод определения высоты башни
    public int GetTowerHeight()
    {
        RectInt bounds = Bounds;
        int maxHeight = bounds.yMin; // Начинаем с минимальной высоты

        // Проходим по всем колонкам и находим самую высокую занятую клетку
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            int columnHeight = GetColumnHeight(x);
            if (columnHeight > maxHeight)
            {
                maxHeight = columnHeight;
            }
        }

        return maxHeight;
    }
    private void Start()
    {
        SpawnPiece();
    }
    public void AfterLock()
    {
        if (IsValidPosition(activePiece, spawnPosition))
        {
            Set(activePiece);
        }
        else
        {
            //print("gameOver");
            GameOver();
        }
    }


    int random;
    public void setRandom()
    {
        random = Random.Range(0, tetrominoes.Length);
    }
    public TetrominoData GetTetrominoData()
    {
        return tetrominoes[random];
    }
    public void SpawnPiece()
    {
        if (GetBoardPC.setViewLine2) { newLoadPeices(); GetBoardPC.setFalseLine(); }
        
        TetrominoData data = tetrominoes[random];

        activePiece.Initialize(this, spawnPosition, data);

        //if (IsValidPosition(activePiece, spawnPosition))
        //{
        //    Set(activePiece);
        //}
        //else
        //{
        //    GameOver();
        //}
        setRandom();
    }

    public void GameOver()
    {
        tilemap.ClearAllTiles();
        randomzapolnenie = 0;
        // Do anything else you want on game over here..
    }
    public void easy()
    {
        FindObjectOfType<BoardPC>().GameOver();
        //GameOver();
    }

    public void Set(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + piece.position;
            tilemap.SetTile(tilePosition, piece.data.tile);
        }
    }

    public void Clear(Piece piece)
    {
        if (piece == null) return;

        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + piece.position;

            // Проверяем что плитка принадлежит этой фигуре перед удалением
            if (tilemap.GetTile(tilePosition) == piece.data.tile)
            {
                tilemap.SetTile(tilePosition, null);
            }
        }

        // Принудительное обновление
        tilemap.RefreshAllTiles();
    }
    public void AddNewRowAndShiftUp()
    {
        // 1. Очищаем активную фигуру перед изменением сетки
        //if (activePiece != null)
        //{
        //    Clear(activePiece);
        //    // Удаляем активную фигуру
        //    //Destroy(activePiece.gameObject);
        //    activePiece = null;
        //}

        RectInt bounds = Bounds;

        // 2. Сдвигаем все существующие плитки ВВЕРХ
        for (int y = bounds.yMax - 1; y > bounds.yMin; y--)
        {
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                //if (activePiece.position.x != x && activePiece.position.y != y)
                //{
                    Vector3Int currentPos = new Vector3Int(x, y, 0);
                    Vector3Int sourcePos = new Vector3Int(x, y - 1, 0);

                    TileBase tile = tilemap.GetTile(sourcePos);
                    tilemap.SetTile(currentPos, tile);
                //}
            }
        }

        // 3. Очищаем самую нижнюю строку
        //for (int x = bounds.xMin; x < bounds.xMax; x++)
        //{
        //    Vector3Int bottomPos = new Vector3Int(x, bounds.yMin, 0);
        //    tilemap.SetTile(bottomPos, null);
        //}

        // 4. Добавляем новую строку снизу
        AddNewBottomRow();

        // 5. Принудительно обновляем tilemap
        //tilemap.RefreshAllTiles();

        // 6. Заспавниваем новую фигуру
        //StartCoroutine(SpawnNewPieceAfterDelay());
    }

    private System.Collections.IEnumerator SpawnNewPieceAfterDelay()
    {
        // Ждем один кадр чтобы tilemap обновился
        yield return null;
        SpawnPiece();
    }
    private void AddNewBottomRow()
    {
        RectInt bounds = Bounds;

        // Создаем паттерн с дырками для баланса
        int holesCount = Random.Range(1, 3); // 1-2 дырки в строке
        HashSet<int> holePositions = new HashSet<int>();

        for (int i = 0; i < holesCount; i++)
        {
            holePositions.Add(Random.Range(bounds.xMin, bounds.xMax));
        }

        // Заполняем новую строку
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            Vector3Int newPos = new Vector3Int(x, bounds.yMin, 0);

            if (!holePositions.Contains(x) && Random.Range(0f, 1f) < 0.7f) // 70% заполнение
            {
                int randomTetromino = Random.Range(0, tetrominoes.Length);
                tilemap.SetTile(newPos, tetrominoes[randomTetromino].tile);
            }
            else
            {
                tilemap.SetTile(newPos, null); // Явно устанавливаем null для дырок
            }
        }

        //Debug.Log($"Добавлено {newRowCells.Count} клеток в новую строку");
    }
    public bool IsValidPosition(Piece piece, Vector3Int position)
    {
        RectInt bounds = Bounds;

        // The position is only valid if every cell is valid
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + position;

            // An out of bounds tile is invalid
            if (!bounds.Contains((Vector2Int)tilePosition))
            {
                return false;
            }

            // A tile already occupies the position, thus invalid
            if (tilemap.HasTile(tilePosition))
            {
                return false;
            }
        }

        return true;
    }
    public void newLoadPeices()
    {
        if (GetBoardPC.newViewLine() >= 1)
        {
            for (int i = 0; i < GetBoardPC.newViewLine() - 1; i++)
            {
                GetComponent<NewPiece>().OnScoreReached();
            }
            GetBoardPC.newNullLine();
        }
    }
    public bool setViewLine2 = false;
    private int newsetline = 0;
    public int newViewLine()
    {
        return newsetline;
    }
    public void newNullLine()
    {
        newsetline = 0;
    }
    public void ClearLines()
    {
        RectInt bounds = Bounds;
        int row = bounds.yMin;
        int r1 = 0;
        // Clear from bottom to top
        while (row < bounds.yMax)
        {
            // Only advance to the next row if the current is not cleared
            // because the tiles above will fall down when a row is cleared
            if (IsLineFull(row))
            {
                LineClear(row); r1++;
            }
            else
            {
                row++;
                //if (r1 == 0) { randomzapolnenie = Random.Range(0, 12); r1 = 1; }

            }
        }
        //
        if (r1 >= 2)
        {
            newsetline += r1;
            //GetBoardPC.HardDrop();
            setViewLine2 = true;
        }
        randomzapolnenie = randomzapolnenie + r1;
        r1 = 0;
    }
    public void setFalseLine()
    {
        setViewLine2 = false;
    }
    public void HardDrop()
    {
        //activePiece.hrd();
    }
    public bool IsLineFull(int row)
    {
        RectInt bounds = Bounds;

        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);

            // The line is not full if a tile is missing
            if (!tilemap.HasTile(position))
            {
                return false;
            }
        }

        return true;
    }
    public void ForceGridUpdate()
    {
        // 1. Очищаем все временные объекты
        if (activePiece != null)
        {
            Clear(activePiece);
        }

        // 2. Обновляем все плитки
        tilemap.RefreshAllTiles();

        // 3. Перестраиваем bounds
        tilemap.CompressBounds();

        // 4. Ждем обновления физики
        StartCoroutine(DelayedGridValidation());
    }

    private System.Collections.IEnumerator DelayedGridValidation()
    {
        yield return new WaitForEndOfFrame();

        // Проверяем валидность всех позиций
        ValidateAllTiles();

        // Восстанавливаем активную фигуру если нужно
        if (activePiece != null)
        {
            Set(activePiece);
        }
    }

    private void ValidateAllTiles()
    {
        RectInt bounds = Bounds;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                TileBase tile = tilemap.GetTile(pos);

                // Можно добавить дополнительную валидацию плиток
                if (tile != null && y >= bounds.yMax - 1)
                {
                    Debug.LogWarning($"Плитка в невалидной позиции: {pos}");
                }
            }
        }
    }// Когда нужно добавить новую строку
    public void AddRowAndUpdate()
    {
        // 1. Останавливаем корутины если есть
        //StopAllCoroutines();

        // 2. Принудительно обновляем сетку
        //ForceGridUpdate();

        // 3. Добавляем строку
        AddNewRowAndShiftUp();

        // 4. Проверяем Game Over
        //CheckGameOverAfterRowAdd();
    }

    private void CheckGameOverAfterRowAdd()
    {
        StartCoroutine(CheckGameOverCoroutine());
    }

    private System.Collections.IEnumerator CheckGameOverCoroutine()
    {
        yield return new WaitForSeconds(0.1f); // Ждем обновления

        if (activePiece != null && !IsValidPosition(activePiece, activePiece.position))
        {
            GameOver();
        }
    }
    public void LineClear(int row)
    {
        RectInt bounds = Bounds;

        // Clear all tiles in the row
        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            tilemap.SetTile(position, null);
        }

        // Shift every row above down one
        while (row < bounds.yMax)
        {
            for (int col = bounds.xMin; col < bounds.xMax; col++)
            {
                Vector3Int position = new Vector3Int(col, row + 1, 0);
                TileBase above = tilemap.GetTile(position);

                position = new Vector3Int(col, row, 0);
                tilemap.SetTile(position, above);
            }

            row++;
        }
    }

}
