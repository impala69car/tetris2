using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
public class BoardPC : MonoBehaviour
{
    [System.Serializable]
    public class DifficultyLevel
    {
        public string name;
        public int piecesPerMinute; // Фигурок в минуту
        public float stepDelay; // Задержка между шагами
        public float aiDecisionDelay; // Скорость принятия решений
        public int scoreMultiplier; // Множитель очков
    }
    [System.Serializable]
    public class SpeedLevel
    {
        public string name;
        public int piecesPerMinute; // Фигур в минуту
        public float stepDelay;     // Задержка между шагами вниз
        public float aiDecisionDelay; // Скорость принятия решений ИИ
        public int minPiecesForLevel; // Минимальное количество фигур для перехода
    }

    [Header("Speed Level System")]
    public SpeedLevel[] speedLevels = new SpeedLevel[]
    {
        new SpeedLevel { name = "Level 1", piecesPerMinute = 25, stepDelay = 1.0f, aiDecisionDelay = 0.3f, minPiecesForLevel = 0 },
        new SpeedLevel { name = "Level 2", piecesPerMinute = 35, stepDelay = 0.7f, aiDecisionDelay = 0.2f, minPiecesForLevel = 10 },
        new SpeedLevel { name = "Level 3", piecesPerMinute = 45, stepDelay = 0.4f, aiDecisionDelay = 0.1f, minPiecesForLevel = 25 },
        new SpeedLevel { name = "Level 4", piecesPerMinute = 60, stepDelay = 0.2f, aiDecisionDelay = 0.05f, minPiecesForLevel = 50 },
        new SpeedLevel { name = "Ultra Fast", piecesPerMinute = 100, stepDelay = 0.05f, aiDecisionDelay = 0.02f, minPiecesForLevel = 100 }
    }; 
    public int currentSpeedLevel = 0;
    public int totalPiecesPlaced = 0;
    [Header("Difficulty Settings")]
    public DifficultyLevel[] difficultyLevels = new DifficultyLevel[]
    {
    new DifficultyLevel
    {
        name = "Легкий",
        piecesPerMinute = 25,
        stepDelay = 1.0f,
        aiDecisionDelay = 0.3f,
        scoreMultiplier = 1
    },
    new DifficultyLevel
    {
        name = "Средний",
        piecesPerMinute = 30,
        stepDelay = 0.7f,
        aiDecisionDelay = 0.2f,
        scoreMultiplier = 2
    },
    new DifficultyLevel
    {
        name = "Сложный",
        piecesPerMinute = 40,
        stepDelay = 0.4f,
        aiDecisionDelay = 0.1f,
        scoreMultiplier = 3
    },
    new DifficultyLevel
    {
        name = "Эксперт",
        piecesPerMinute = 100,
        stepDelay = 0.2f,
        aiDecisionDelay = 0.05f,
        scoreMultiplier = 5
    }
    };
    public int currentDifficulty = 0;
    public int targetPiecesPerMinute = 25;

    [Header("Game Statistics")]
    public int piecesPlaced { get; private set; }
    public float gameTime { get; private set; }
    public int score;
    public int linesCleared;
    public Tilemap tilemap { get; private set; }
    public PiecePc activePiece { get; private set; }

    public TetrominoData[] tetrominoes;
    public Vector2Int boardSize = new Vector2Int(10, 20);
    public Vector3Int spawnPosition = new Vector3Int(16, 8, 0);
    //[SerializeField] private Text GetText;
    //[SerializeField] private Text GetText2;
    private float Scored = 0; private Grid grid;
    //private Tilemap tilemap;
    public void SetCrDiff(int dif)
    {
        currentDifficulty = dif; 
        UpdateDifficultyBasedOnPerformance(dif);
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
        grid = GetComponent<Grid>();
        tilemap = GetComponentInChildren<Tilemap>();

        // Принудительная инициализация Grid
        if (grid != null)
        {
            grid.cellSize = new Vector3(1, 1, 0);
            grid.cellGap = new Vector3(0, 0, 0);
            grid.cellLayout = GridLayout.CellLayout.Rectangle;
            grid.cellSwizzle = GridLayout.CellSwizzle.XYZ;
        }
        currentDifficulty = 3;
        tilemap = GetComponentInChildren<Tilemap>();
        activePiece = GetComponentInChildren<PiecePc>();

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
    public int getTower(int x) 
    {
        RectInt bounds = Bounds;
        int maxHeight = bounds.yMin;
        maxHeight = GetColumnHeight(x);
        return maxHeight;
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

    public void ApplySpeedLevel(int levelIndex)
    {
        if (levelIndex >= 0 && levelIndex < speedLevels.Length)
        {
            currentSpeedLevel = levelIndex;
            SpeedLevel level = speedLevels[levelIndex];

            // Применяем настройки скорости к активной фигуре
            if (activePiece != null)
            {
                activePiece.stepDelay = level.stepDelay;
                activePiece.aiDecisionDelay = level.aiDecisionDelay;
                activePiece.moveDelay = level.aiDecisionDelay * 0.5f; // Движение быстрее решений
            }

            //Debug.Log($"Уровень скорости: {level.name} - {level.piecesPerMinute} фигур/мин");
        }
    }

    public void PiecePlaced(int p1)
    {
        totalPiecesPlaced=p1;
        CheckLevelProgression();
    }

    private void CheckLevelProgression()
    {
        // Проверяем, можно ли перейти на следующий уровень
        for (int i = speedLevels.Length - 1; i >= 0; i--)
        {
            if (/*totalPiecesPlaced >= speedLevels[i].minPiecesForLevel &&*/ i > currentSpeedLevel)
            {
                ApplySpeedLevel(i);print("level" + i);
                break;
            }
        }
    }
    public float retTime()
    {
        return activePiece.retTime();
    }
    private void Start()
    {
        randomzapolnenie = 0;
        ApplySpeedLevel(0);
        setRandom();
        SpawnPiece();
        // Инициализация уровня сложности
        SetDifficulty(currentDifficulty);

        // Запуск таймера игры
        //InvokeRepeating("UpdateGameTime", 1f, 1f);
    }
    private void UpdateGameTime()
    {
        gameTime += 1f;
        //UpdateDifficultyBasedOnPerformance();
    }
    private void UpdateDifficultyBasedOnPerformance(int df)
    {
        if (gameTime > 0)
        {
            int currentPPM = Mathf.RoundToInt(piecesPlaced / (gameTime / 60f));

            // Автоматическое повышение сложности
            if (currentPPM >= targetPiecesPerMinute && currentDifficulty < difficultyLevels.Length - 1)
            {
                SetDifficulty(df);
            }
            // Понижение сложности если слишком медленно
            else if (currentPPM < targetPiecesPerMinute - 5 && currentDifficulty > 0)
            {
                SetDifficulty(df);
            }
        }
    }
    public void SetDifficulty(int level)
    {
        if (level >= 0 && level < difficultyLevels.Length)
        {
            currentDifficulty = level;
            DifficultyLevel difficulty = difficultyLevels[level];

            // Применяем настройки сложности к активной фигуре
            if (activePiece != null)
            {
                activePiece.stepDelay = difficulty.stepDelay;
                activePiece.aiDecisionDelay = difficulty.aiDecisionDelay;
            }

            targetPiecesPerMinute = difficulty.piecesPerMinute;
            //Debug.Log($"Установлена сложность: {difficulty.name}");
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
        if (GetBoard.setViewLine2) { LineZapolnenie(); GetBoard.setFalseLine(); }
        // Убеждаемся что предыдущая фигура уничтожена
        //if (activePiece != null)
        //{
        //    Debug.LogWarning("Активная фигура уже существует! Уничтожаем...");
        //    DestroyImmediate(activePiece.gameObject);
        //    activePiece = null;
        //}

        
        //if(random == 6) { }
        TetrominoData data = tetrominoes[random];
        GameObject pieceObject = new GameObject("Piece");
        //activePiece.Initialize(this, spawnPosition, data);
        pieceObject.transform.SetParent(transform);
        //print("pos" + spawnPosition);

        // Обновляем статистику
        UpdateStatistics();
        tilemap.RefreshAllTiles();
        // СНАЧАЛА устанавливаем фигуру на поле
        activePiece.Initialize(this, spawnPosition, data);
        //if (IsValidPosition(activePiece, spawnPosition))
        //{
        //    Set(activePiece);//print(activePiece);
        //}
        //else
        //{
        //    GameOver();
        //}
        // Ждем один кадр чтобы все отобразилось
        StartCoroutine(DelayedAIActivation());
        
        if (activePiece != null)
        {
            SpeedLevel currentLevel = speedLevels[currentSpeedLevel];
            activePiece.stepDelay = currentLevel.stepDelay;
            activePiece.aiDecisionDelay = currentLevel.aiDecisionDelay;
            activePiece.moveDelay = currentLevel.aiDecisionDelay * 0.5f;
        }
        setRandom();
    }
    private System.Collections.IEnumerator DelayedAIActivation()
    {
        // Ждем пока фигура полностью отобразится
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame(); // Двойная задержка для надежности

        // Принудительно обновляем tilemap
        tilemap.RefreshAllTiles();

        // Теперь можно разрешить ИИ принимать решения
        if (activePiece != null)
        {
            activePiece.EnableAI();
        }
    }
    private bool IsValidGridPosition(Vector3Int position)
    {
        RectInt bounds = Bounds;
        return bounds.Contains((Vector2Int)position);
    }

    private void UpdateStatistics()
    {
        int currentPPM = gameTime > 0 ? Mathf.RoundToInt(piecesPlaced / (gameTime / 60f)) : 0;

        // Можно выводить в UI
        //Debug.Log($"Фигурок/мин: {currentPPM}, Цель: {targetPiecesPerMinute}");
    }
    public void GameOver()
    {
        tilemap.ClearAllTiles();
        randomzapolnenie = 0;
        //print(currentDifficulty);
        // Do anything else you want on game over here..
    }

    public void Set(PiecePc piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + piece.position;
            tilemap.SetTile(tilePosition, piece.data.tile);
            if (IsValidGridPosition(tilePosition))
            {
                tilemap.SetTile(tilePosition, piece.data.tile);
            }
        }
        ForceTilemapRefresh();
    }

    public void Clear(PiecePc piece)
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
    private void ForceTilemapRefresh()
    {
        // Метод 1: Принудительное обновление через компоенты
        if (tilemap != null)
        {
            tilemap.RefreshAllTiles();

            // Дополнительные методы принудительного обновления
            tilemap.CompressBounds();

            // Обновление коллайдеров если есть
            TilemapCollider2D collider = tilemap.GetComponent<TilemapCollider2D>();
            if (collider != null)
            {
                collider.ProcessTilemapChanges();
            }
        }

        // Метод 2: Принудительный ререндер
        StartCoroutine(ForceRerenderNextFrame());
    }
    public void HardDrop()
    {
        //activePiece.hrd();
    }
    private System.Collections.IEnumerator ForceRerenderNextFrame()
    {
        yield return new WaitForEndOfFrame();

        if (tilemap != null)
        {
            tilemap.RefreshAllTiles();
        }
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
    }
    // Когда нужно добавить новую строку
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
    public void AddNewRowAndShiftUp()
    {    // 1. Очищаем активную фигуру перед изменением сетки
        //if (activePiece != null)
        //{
        //    Clear(activePiece);
        //    // Удаляем активную фигуру
        //    Destroy(activePiece.gameObject);
        //    activePiece = null;
        //}
        RectInt bounds = Bounds;

        // 1. Сдвигаем все строки вверх на одну позицию
        for (int y = bounds.yMax - 1; y > bounds.yMin; y--)
        {
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                Vector3Int currentPos = new Vector3Int(x, y, 0);
                Vector3Int lowerPos = new Vector3Int(x, y - 1, 0);

                // Копируем плитку из нижней позиции в текущую
                TileBase tile = tilemap.GetTile(lowerPos);
                tilemap.SetTile(currentPos, tile);
            }
        }

        //// 2. Очищаем самую нижнюю строку
        //for (int x = bounds.xMin; x < bounds.xMax; x++)
        //{
        //    Vector3Int bottomPos = new Vector3Int(x, bounds.yMin, 0);
        //    tilemap.SetTile(bottomPos, null);
        //}

        // 3. Добавляем новую строку снизу (опционально - с некоторыми плитками)
        AddNewBottomRow();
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
    }
    public void AddNewRowWithGap()
    {
        RectInt bounds = Bounds;

        // Сдвигаем все вверх
        for (int y = bounds.yMax - 1; y > bounds.yMin; y--)
        {
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                Vector3Int currentPos = new Vector3Int(x, y, 0);
                Vector3Int lowerPos = new Vector3Int(x, y - 1, 0);
                TileBase tile = tilemap.GetTile(lowerPos);
                tilemap.SetTile(currentPos, tile);
            }
        }

        // Добавляем новую строку с одной дыркой
        int gapPosition = Random.Range(bounds.xMin, bounds.xMax);
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            Vector3Int bottomPos = new Vector3Int(x, bounds.yMin, 0);
            if (x != gapPosition)
            {
                int randomTetromino = Random.Range(0, tetrominoes.Length);
                tilemap.SetTile(bottomPos, tetrominoes[randomTetromino].tile);
            }
            else
            {
                tilemap.SetTile(bottomPos, null);
            }
        }
    }
    public bool IsValidPosition(PiecePc piece, Vector3Int position)
    {
        RectInt bounds = Bounds;
        //print(piece.cells.Length);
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
    private int randomzapolnenie = 0;
    public void LineZapolnenie()
    {
        if (GetBoard.newViewLine()>=1)
        {
            for (int i = 0; i < GetBoard.newViewLine() - 1; i++)
            {
                GetComponent<NewPiecePc>().OnScoreReached();
            }
            GetBoard.newNullLine();
        }
    }
    [SerializeField]public Board GetBoard;
    public bool setViewLine2=false;
    private int newsetline = 0;
    public int newViewLine()
    {
        return newsetline;
    }
    public void newNullLine()
    {
        newsetline = 0;
    }
    public int retLines()
    {
        return randomzapolnenie;
    }
    public int ClearLines()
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
                LineClear(row);r1++; ForceLineClearUpdate(row);
            }
            else
            {
                row++;
            }
        }
        if (r1 >= 2)
        {
            newsetline += r1;
            //GetBoardPC.HardDrop();
            setViewLine2 = true;
        }
        ForceTilemapRefresh();
        randomzapolnenie = randomzapolnenie + r1;
        return r1;
    }
    public void setFalseLine()
    {
        setViewLine2 = false;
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


            row++; Scored += (row / 10);
        }
    }
    private void ForceLineClearUpdate(int clearedRow)
    {
        // Специальное обновление для очищенных линий
        RectInt bounds = Bounds;

        // Обновляем все тайлы выше очищенной линии
        for (int y = clearedRow + 1; y < bounds.yMax; y++)
        {
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (tilemap.HasTile(pos))
                {
                    // Принудительное обновление конкретного тайла
                    TileBase tile = tilemap.GetTile(pos);
                    tilemap.SetTile(pos, null);
                    tilemap.SetTile(pos, tile);
                }
            }
        }
    }
    public int SimulateLinesCleared(PiecePc piece, Vector3Int position)
    {
        // Временное размещение фигуры
        HashSet<Vector2Int> simulatedCells = new HashSet<Vector2Int>();
        foreach (var cell in piece.cells)
        {
            simulatedCells.Add((Vector2Int)(cell + position));
        }

        int linesCleared = 0;

        // Проверяем все строки, которые затрагивает фигура
        for (int y = position.y; y > position.y - 4; y--)
        {
            if (y < Bounds.yMin) continue;

            bool lineFull = true;
            for (int x = Bounds.xMin; x < Bounds.xMax; x++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (!tilemap.HasTile(pos) && !simulatedCells.Contains((Vector2Int)pos))
                {
                    lineFull = false;
                    break;
                }
            }

            if (lineFull) linesCleared++;
        }

        return linesCleared;
    }

    public int CountHoles(PiecePc piece, Vector3Int position)
    {
        int holes = 0;
        foreach (var cell in piece.cells)
        {
            Vector3Int checkPos = cell + position + Vector3Int.down;
            while (checkPos.y >= Bounds.yMin)
            {
                if (!tilemap.HasTile(checkPos))
                {
                    holes++;
                }
                checkPos += Vector3Int.down;
            }
        }
        return holes;
    }

    public int CalculateRoughness(PiecePc piece, Vector3Int position)
    {
        int roughness = 0;
        int[] heightMap = new int[boardSize.x];

        // Строим карту высот
        for (int x = 0; x < boardSize.x; x++)
        {
            for (int y = position.y; y >= Bounds.yMin; y--)
            {
                Vector3Int pos = new Vector3Int(x - boardSize.x / 2, y, 0);
                if (tilemap.HasTile(pos))
                {
                    heightMap[x] = y;
                    break;
                }
            }
        }

        // Добавляем новую фигуру в карту высот
        foreach (var cell in piece.cells)
        {
            int x = cell.x + position.x + boardSize.x / 2;
            if (x >= 0 && x < boardSize.x)
            {
                heightMap[x] = Mathf.Max(heightMap[x], cell.y + position.y);
            }
        }

        // Считаем перепады высот
        for (int x = 1; x < boardSize.x; x++)
        {
            roughness += Mathf.Abs(heightMap[x] - heightMap[x - 1]);
        }

        return roughness;
    }
}
