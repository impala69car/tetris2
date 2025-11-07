using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class PiecePc : MonoBehaviour
{
    public BoardPC boardpc { get; private set; }
    public TetrominoData data { get; private set; }
    public Vector3Int[] cells { get; private set; }
    public Vector3Int position { get; private set; }
    public int rotationIndex { get; private set; }

    public float stepDelay = 1f; // Задержка между шагами вниз
    public float moveDelay = 0.1f; // Задержка между движениями вбок
    public float lockDelay = 0.5f; // Задержка перед фиксацией фигуры
    public float aiDecisionDelay = 0.5f; // Задержка между решениями ИИ

    private float stepTime; private int stepTime2;
    private float moveTime;
    private float lockTime;
    private float aiDecisionTime; private bool isInitialized = false; 
    private float initializationTime;
    private bool aiEnabled = false;
    private bool aiDecisionMade = false; // Флаг, что решение уже принято
    private Vector3Int targetPosition; // Целевая позиция
    private int targetRotation; // Целевой поворот
    [Header("Scoring System")]
    public int singleLineScore = 100;
    public int doubleLineScore = 300;
    public int tripleLineScore = 500;
    public int tetrisScore = 800;
    public int softDropScore = 1; // Очки за ускоренное падение
    public int hardDropScore = 2; // Очки за моментальное падение

    private BoardPC board;
    private int softDropCounter = 0;
    [SerializeField] private Text piecesPerMinuteText;
    public void Initialize(BoardPC board, Vector3Int position, TetrominoData data)
    {
        this.data = data;
        this.boardpc = board;
        this.position = position;

        rotationIndex = 0;
        stepTime = Time.time + stepDelay;
        //stepTime2 = Time.time + stepDelay;
        moveTime = Time.time + moveDelay;
        lockTime = 0f;
        aiDecisionTime = Time.time + aiDecisionDelay;

        if (cells == null)
        {
            cells = new Vector3Int[data.cells.Length];
        }

        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = (Vector3Int)data.cells[i];
        }

        // Устанавливаем флаг что фигура инициализирована
        isInitialized = true;
        aiDecisionMade = false; // Сбрасываем флаг решения

        // Принудительно отображаем фигуру
        boardpc.Set(this);
        initializationTime = Time.time;
        aiEnabled = false; // ИИ отключен до явного разрешения
        //Debug.Log("Фигура инициализирована, ждем перед принятием решения");
    }
    private bool isUpdating = false; 
    public float retTime()
    {
        return stepTime;
    }
    private System.Collections.IEnumerator SafeUpdate()
    {
        isUpdating = true;

        // 1. Сначала очищаем
        boardpc.Clear(this);

        // Ждем один кадр для применения изменений
        yield return new WaitForEndOfFrame();

        // 2. Логика движения и поворотов
        lockTime += Time.deltaTime;

        if (Time.time > aiDecisionTime)
        {
            MakeAIDecision();
            aiDecisionTime = Time.time + aiDecisionDelay;
        }

        if (Time.time > stepTime)
        {
            Step();
            stepTime = Time.time + stepDelay;
        }

        // 3. Устанавливаем новую позицию
        boardpc.Set(this);

        // Ждем еще кадр для отображения
        yield return new WaitForEndOfFrame();

        isUpdating = false;
    }
    public void EnableAI()
    {
        aiEnabled = true;
        aiDecisionMade = false; // Сбрасываем флаг решений
        aiDecisionTime = Time.time + aiDecisionDelay; // Перезапускаем таймер

        //Debug.Log("ИИ активирован для фигуры");
    }
    private void Update()
    {
        //if (isUpdating) return;
        if (!isInitialized || !aiEnabled) return;
        //StartCoroutine(SafeUpdate());
        boardpc.Clear(this);
        //if(transform.position ==)
        lockTime += Time.deltaTime;

        if (Time.time > aiDecisionTime && !aiDecisionMade)
        {
            MakeAIDecision(); // Принимаем решение только один раз
            aiDecisionMade = true;
            aiDecisionTime = Time.time + aiDecisionDelay;
        }

        // Если решение принято, выполняем действия
        if (aiDecisionMade)
        {
            //print("Выполняем движение к целевой позиции");
            ExecuteBestMoveOnce(); // Выполняем движение к целевой позиции
        }

        // Автоматическое движение вниз
        if (Time.time > stepTime)
        {
            Step();//print(stepTime);
            stepTime = Time.time + stepDelay;
            
        }
        //stepTime2 += Time.time;
        boardpc.Set(this);
        piecesPerMinuteText.text = $"поражение: {stepTime2} ";
    }
    float heightWeight = -0.5f;    // Влияние высоты
    float holesWeight = -1.0f;     // Штраф за дыры
    float bumpinessWeight = -0.2f; // Штраф за неровности
    float linesWeight = 1.0f;      // Поощрение за полные линии

    private bool ValidatePiecePosition()
    {
        // Проверяем что все клетки фигуры валидны
        for (int i = 0; i < cells.Length; i++)
        {
            Vector3Int tilePosition = cells[i] + position;
            if (boardpc.tilemap.HasTile(tilePosition))
            {
                return false; // Конфликт с существующими плитками
            }
        }
        return true;
    }
    // Дополнительно улучшим MakeAIDecision для приоритета очистки линий
    private void MakeAIDecision()
    {
        // Проверяем текущую высоту башни
        int currentHeight = boardpc.GetTowerHeight();
        bool isDangerous = boardpc.IsTowerDangerouslyHigh(19);

        if (isDangerous&&currentHeight>=9)
        {
            Debug.Log($"Внимание! Высота башни: {currentHeight}, опасно высоко!");
            stepTime2++;
            boardpc.GameOver();
            // Можно добавить специальную логику для опасных ситуаций
        }

        // ... остальная логика принятия решений ...
        // Дополнительная проверка что фигура правильно отобразилась
        if (!ValidatePiecePosition())
        {
            Debug.LogWarning("Фигура в невалидной позиции, откладываем решение");
            aiDecisionMade = false;
            aiDecisionTime = Time.time + 0.1f; // Повторяем через 0.1 сек
            return;
        }

        targetPosition = position;
        targetRotation = rotationIndex;
        float bestScore = float.MinValue;

        Vector3Int[] originalCells = new Vector3Int[cells.Length];
        Array.Copy(cells, originalCells, cells.Length);
        int originalRotation = rotationIndex;

        // Сначала проверяем варианты, которые очищают линии
        for (int rotation = 0; rotation < 4; rotation++)
        {
            ApplyRotation(rotation);

            for (int xOffset = -boardpc.boardSize.x / 2; xOffset <= boardpc.boardSize.x / 2; xOffset++)
            {
                Vector3Int testPosition = new Vector3Int(
                    position.x + xOffset,
                    position.y,
                    position.z);

                if (boardpc.IsValidPosition(this, testPosition))
                {
                    Vector3Int droppedPosition = SimulateDrop(testPosition);
                    float score = EvaluatePosition(droppedPosition);

                    // Дополнительный бонус за очистку 3+ линий
                    HashSet<Vector2Int> testCells = new HashSet<Vector2Int>();
                    foreach (var cell in cells)
                    {
                        testCells.Add((Vector2Int)(cell + droppedPosition));
                    }
                    int lines = CountPotentialLinesCleared(testCells);
                    if (lines >= 3) score += 300f; // Очень большой бонус

                    if (score > bestScore)
                    {
                        bestScore = score;
                        targetPosition = droppedPosition;
                        targetRotation = rotation;
                    }
                }
            }

            Array.Copy(originalCells, cells, cells.Length);
            rotationIndex = originalRotation;
        }

        Array.Copy(originalCells, cells, cells.Length);
        rotationIndex = originalRotation;

        //Debug.Log($"Лучший поворот: {targetRotation}, позиция: {targetPosition}, оценка: {bestScore}");
        //ExecuteBestMoveOnce();
        //HardDrop();
    }

    private void ApplyRotation(int targetRotationIndex)
    {
        // Сохраняем оригинальное состояние
        Vector3Int originalPosition = position;
        int originalRotation = rotationIndex;
        Vector3Int[] originalCells = new Vector3Int[cells.Length];
        Array.Copy(cells, originalCells, cells.Length);

        // Сбрасываем к базовым клеткам
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = (Vector3Int)data.cells[i];
        }

        // Применяем нужное количество поворотов
        rotationIndex = 0;
        for (int i = 0; i < targetRotationIndex; i++)
        {
            RotateOnce();
        }

        // Проверяем и корректируем позицию если нужно
        if (!TestPosition())
        {
            Vector3Int correctedPosition = TryFindValidPosition(originalPosition);
            if (correctedPosition != originalPosition)
            {
                position = correctedPosition;
            }
            else
            {
                // Если не нашли валидную позицию - восстанавливаем оригинал
                position = originalPosition;
                rotationIndex = originalRotation;
                Array.Copy(originalCells, cells, cells.Length);
            }
        }
    }
    private void RotateOnce()
    {
        int originalRotation = rotationIndex;
        Vector3Int originalPosition = position;
        rotationIndex = (rotationIndex + 1) % 4;

        // Сохраняем оригинальные клетки
        Vector3Int[] originalCells = new Vector3Int[cells.Length];
        Array.Copy(cells, originalCells, cells.Length);

        // Применяем поворот на 90 градусов по часовой стрелке
        for (int i = 0; i < cells.Length; i++)
        {
            Vector3 cell = cells[i];
            // Поворот: (x, y) → (y, -x)
            cells[i] = new Vector3Int(
                Mathf.RoundToInt(cell.y),
                Mathf.RoundToInt(-cell.x),
                0
            );
        }

        // Если поворот невозможен - пытаемся найти валидную позицию
        if (!TestPosition())
        {
            Vector3Int correctedPosition = TryFindValidPosition(originalPosition);

            if (correctedPosition != originalPosition)
            {
                position = correctedPosition;
            }
            else
            {
                // Если не нашли - откатываем
                rotationIndex = originalRotation;
                Array.Copy(originalCells, cells, cells.Length);
            }
        }
    }

    //public float stepDelay2 = 2f; // Увеличиваем с 1f до 2f (в 2 раза медленнее)
    //public float moveDelay2 = 0.2f;
    //public float lockDelay2 = 1f;
    private void ExecuteBestMoveOnce()
    {
        // 1. Сначала выполняем поворот (если нужно)
        if (rotationIndex != targetRotation)
        {
            int rotationDiff = (targetRotation - rotationIndex + 4) % 4;

            // Выбираем кратчайший путь
            if (rotationDiff == 3)
            {
                Rotate(-1); // Лучше повернуть 1 раз против часовой, чем 3 по часовой
            }
            else
            {
                Rotate(1); // Поворот по часовой
            }
            return;
        }

        // 2. Затем выполняем горизонтальное движение (если нужно)
        if (position.x != targetPosition.x)
        {
            int moveX = targetPosition.x - position.x;
            Move(new Vector2Int(Mathf.Clamp(moveX, -1, 1), 0));
            //if (stepDelay <= 0.06f) { Move(new Vector2Int(targetPosition.x, 0)); Lock(); }
            return;
        }

        //3.Если уже на целевой позиции -ускоряем падение
        //stepDelay = 0.05f; // Очень быстрое падение
        
        // Проверяем, можем ли двигаться вниз
        if ( stepDelay == 0.05f)
        {
            if (Move(Vector2Int.down))
            {
                print(stepDelay);
            }
            //    if (lockTime >= lockDelay)
            //    {
            //        Lock();
            //        aiDecisionMade = false; /*print(stepDelay);*/
            //        // НЕ сбрасываем stepDelay - он управляется системой уровней
            //    }
        }
    }
    private void RotEval(int direction)
    {
        if (direction == 0) return;

        int originalRotation = rotationIndex;
        rotationIndex = Wrap(rotationIndex + direction, 0, 4);

        // Используем предопределенные клетки для каждого поворота
        Vector2Int[] rotatedCells = data.GetCellsForRotation(rotationIndex);
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = new Vector3Int(rotatedCells[i].x, rotatedCells[i].y, 0);
        }
        // Если поворот невозможен - откатить
        if (!TestPosition())
        {
            rotationIndex = originalRotation;
            // Восстанавливаем оригинальные клетки
            Vector2Int[] originalCells = data.GetCellsForRotation(originalRotation);
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i] = new Vector3Int(originalCells[i].x, originalCells[i].y, 0);
            }
        }
    }
    private void RotateForEvaluation(int direction)
    {
        if (direction == 0) return;

        int originalRotation = rotationIndex;
        rotationIndex = Wrap(rotationIndex + direction, 0, 4);

        // Применяем матрицу поворота к клеткам
        for (int i = 0; i < cells.Length; i++)
        {
            Vector3 originalCell = new Vector3(data.cells[i].x, data.cells[i].y, 0);
            Vector3 rotatedCell = originalCell;

            for (int r = 0; r < Mathf.Abs(direction); r++)
            {
                if (direction > 0)
                {
                    rotatedCell = new Vector3(rotatedCell.y, -rotatedCell.x, 0);
                }
                else
                {
                    rotatedCell = new Vector3(-rotatedCell.y, rotatedCell.x, 0);
                }
            }

            cells[i] = new Vector3Int(
                Mathf.RoundToInt(rotatedCell.x),
                Mathf.RoundToInt(rotatedCell.y),
                0
            );
        }

        // Если поворот невозможен - откатить
        if (!TestPosition())
        {
            rotationIndex = originalRotation;
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i] = (Vector3Int)data.cells[i];
            }
        }
    }

    private void RotateForEvaluation22(int direction)
    {
        int bestRotation = rotationIndex;
        if (direction == 0)
        {
            return;
        }
        //return;

        int originalRotation = rotationIndex;
        rotationIndex = Wrap(rotationIndex + direction, 0, 4);
        //print("rotindex" + rotationIndex);
        // Применяем матрицу поворота к клеткам
        for (int i = 0; i < cells.Length; i++)
        {
            Vector3 originalCell = new Vector3(data.cells[i].x, data.cells[i].y, 0); // Базовые координаты клетки

            // Применяем поворот в зависимости от текущего rotationIndex
            Vector3 rotatedCell = originalCell;

            // Поворачиваем клетку в соответствии с текущим rotationIndex
            for (int r = 0; r < Mathf.Abs(direction); r++)
            {
                if (direction > 0)
                {
                    //print("Поворот по часовой стрелке (x, y) → (y, -x)");
                    // Поворот по часовой стрелке (x, y) → (y, -x)
                    rotatedCell = new Vector3(
                        rotatedCell.y,
                        -rotatedCell.x,
                        0
                    );
                }
                else
                {
                    //print("Поворот против стрелке (x, y) → (-y, x)");
                    // Поворот против часовой стрелки (x, y) → (-y, x)
                    rotatedCell = new Vector3(
                        -rotatedCell.y,
                        rotatedCell.x,
                        0
                    );
                }
            }

            cells[i] = new Vector3Int(
                Mathf.RoundToInt(rotatedCell.x),
                Mathf.RoundToInt(rotatedCell.y),
                0
            );
        }

        // Если поворот невозможен - откатить
        if (!TestPosition())
        {
            rotationIndex = originalRotation;
            // Восстанавливаем оригинальные клетки
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i] = (Vector3Int)data.cells[i];
            }
            // Применяем оригинальные повороты
            for (int r = 0; r < originalRotation; r++)
            {
                for (int i = 0; i < cells.Length; i++)
                {
                    Vector3 cell = cells[i];
                    cells[i] = new Vector3Int(
                        Mathf.RoundToInt(cell.y),
                        Mathf.RoundToInt(-cell.x),
                        0
                    );
                }
            }
        }
    }
    private Vector3Int SimulateDrp(Vector3Int startPosition)
    {
        Vector3Int droppedPosition = Vector3Int.back;

        return droppedPosition;
    }
    private Vector3Int SimulateDrop(Vector3Int startPosition)
    {
        Vector3Int droppedPosition = startPosition;

        while (boardpc.IsValidPosition(this, droppedPosition + Vector3Int.down))
        {
            droppedPosition += Vector3Int.down;
            //print(droppedPosition);
        }
        SimulateDrp(startPosition);
        return droppedPosition;
    }
    private float EvaluatePosition(Vector3Int position)
    {
        // Временно размещаем фигуру для симуляции
        HashSet<Vector2Int> simulatedCells = new HashSet<Vector2Int>();
        foreach (var cell in cells)
        {
            simulatedCells.Add((Vector2Int)(cell + position));
        }
        // 1. Текущая высота башни (чем выше - тем опаснее)
        int currentTowerHeight = boardpc.GetTowerHeight();
        float heightPenalty = -currentTowerHeight * 2f;

        // 2. Высота после размещения фигуры
        int newTowerHeight = CalculateNewTowerHeight(simulatedCells);
        float newHeightPenalty = -newTowerHeight * 2f;

        // 3. Разница в высоте (штраф за увеличение высоты)
        float heightIncreasePenalty = 0f;
        if (newTowerHeight > currentTowerHeight)
        {
            heightIncreasePenalty = -(newTowerHeight - currentTowerHeight) * 10f;
        }

        // 4. Опасность приближения к верху
        float dangerPenalty = CalculateDangerPenalty(newTowerHeight);
        // 1. Количество очищаемых линий (самый важный параметр)
        int linesCleared = CountPotentialLinesCleared(simulatedCells);
        float linesScore = linesCleared * 200f; // Увеличиваем вес

        // 2. Высота размещения (чем ниже - тем лучше)
        float heightScore = -position.y * 0.3f;

        // 2. Создание и заполнение "колодцев" для будущих комбо
        float wellScore = EvaluateWellCreation(simulatedCells, position);
        // 3. Заполнение углов и краев
        float edgeFillScore = CalculateEdgeFillScore(simulatedCells, position);

        // 4. Создание "дырок" (очень плохо)
        int holes = CountPotentialHoles(simulatedCells);
        float holesScore = -holes * 50f;

        // 5. Гладкость поверхности
        int roughness = CalculateSurfaceRoughness(simulatedCells);
        float roughnessScore = -roughness * 2f;

        // 6. Бонус за заполнение конкретных проблемных зон
        float problemZoneScore = CalculateProblemZoneScore(simulatedCells);
        // 6. Бонус за создание идеальных "колодцев" для I-фигур
        float iWellBonus = CalculateIWellBonus(simulatedCells);
        return heightPenalty + newHeightPenalty + heightIncreasePenalty + dangerPenalty + (iWellBonus*1.35f)+linesScore + heightScore + (wellScore*0.075f) +holesScore + roughnessScore + problemZoneScore;// + iWellBonus;
        //return linesScore + wellScore + heightScore + holesScore + roughnessScore + iWellBonus;
        //return heightPenalty + newHeightPenalty + heightIncreasePenalty + dangerPenalty + ...;
    }
    private float EvaluateWellCreation(HashSet<Vector2Int> simulatedCells, Vector3Int piecePosition)
    {
        float score = 0f;
        RectInt bounds = boardpc.Bounds;

        // Анализируем поле после размещения фигуры
        bool[,] occupied = CreateOccupationMap(simulatedCells);

        // Ищем существующие "колодцы" и оцениваем их заполнение
        score += EvaluateExistingWells(occupied, simulatedCells);

        // Оцениваем создание новых "колодцев" для будущих комбо
        score += EvaluateNewWellPotential(occupied, piecePosition);

        return score;
    }
    private bool[,] CreateOccupationMap(HashSet<Vector2Int> simulatedCells)
    {
        bool[,] occupied = new bool[boardpc.boardSize.x, boardpc.boardSize.y];

        for (int x = 0; x < boardpc.boardSize.x; x++)
        {
            for (int y = 0; y < boardpc.boardSize.y; y++)
            {
                Vector3Int pos = new Vector3Int(
                    x + boardpc.Bounds.xMin,
                    y + boardpc.Bounds.yMin,
                    0
                );
                occupied[x, y] = boardpc.tilemap.HasTile(pos) ||
                                 simulatedCells.Contains((Vector2Int)pos);
            }
        }

        return occupied;
    }
    private float EvaluateExistingWells(bool[,] occupied, HashSet<Vector2Int> simulatedCells)
    {
        float score = 0f;
        int wellDepth = 0;

        for (int x = 0; x < boardpc.boardSize.x; x++)
        {
            // Находим глубину "колодца" в этой колонке
            int currentWellDepth = CalculateWellDepth(occupied, x);

            if (currentWellDepth >= 2) // Колодец глубиной 2+ клетки
            {
                // Бонус за заполнение колодца
                if (IsWellBeingFilled(x, currentWellDepth, simulatedCells))
                {
                    score += currentWellDepth * 25f; // Больший бонус за более глубокие колодцы

                    // Особый бонус за заполнение колодца который даст комбо
                    if (currentWellDepth >= 3)
                    {
                        score += 50f;
                    }
                }
            }

            wellDepth += currentWellDepth;
        }

        // Общий бонус за наличие глубоких колодцев
        if (wellDepth >= 6) // Если есть несколько хороших колодцев
        {
            score += 30f;
        }

        return score;
    }
    private int CalculateWellDepth(bool[,] occupied, int column)
    {
        int depth = 0;
        bool foundTop = false;

        for (int y = boardpc.boardSize.y - 1; y >= 0; y--)
        {
            if (occupied[column, y])
            {
                foundTop = true;
            }
            else if (foundTop)
            {
                // Проверяем что по бокам есть стенки (признак колодца)
                bool hasLeftWall = column == 0 || occupied[column - 1, y];
                bool hasRightWall = column == boardpc.boardSize.x - 1 || occupied[column + 1, y];

                if (hasLeftWall && hasRightWall)
                {
                    depth++;
                }
                else
                {
                    break; // Это не колодец, а просто дырка
                }
            }
        }

        return depth;
    }
    private float EvaluatePosition2(Vector3Int position)
    {
        HashSet<Vector2Int> simulatedCells = new HashSet<Vector2Int>();
        foreach (var cell in cells)
        {
            simulatedCells.Add((Vector2Int)(cell + position));
        }

        // 1. Текущая высота башни (чем выше - тем опаснее)
        int currentTowerHeight = boardpc.GetTowerHeight();
        float heightPenalty = -currentTowerHeight * 2f;

        // 2. Высота после размещения фигуры
        int newTowerHeight = CalculateNewTowerHeight(simulatedCells);
        float newHeightPenalty = -newTowerHeight * 2f;

        // 3. Разница в высоте (штраф за увеличение высоты)
        float heightIncreasePenalty = 0f;
        if (newTowerHeight > currentTowerHeight)
        {
            heightIncreasePenalty = -(newTowerHeight - currentTowerHeight) * 10f;
        }

        // 4. Опасность приближения к верху
        float dangerPenalty = CalculateDangerPenalty(newTowerHeight);

        // ... остальные критерии оценки ...

        return heightPenalty + newHeightPenalty + heightIncreasePenalty + dangerPenalty;// + ...;
    }

    private int CalculateNewTowerHeight(HashSet<Vector2Int> simulatedCells)
    {
        RectInt bounds = boardpc.Bounds;
        int maxHeight = bounds.yMin;

        // Проходим по всем колонкам и находим самую высокую клетку
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            int columnMaxHeight = bounds.yMin;

            // Проверяем существующие плитки
            for (int y = bounds.yMax - 1; y >= bounds.yMin; y--)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (boardpc.tilemap.HasTile(pos) || simulatedCells.Contains((Vector2Int)pos))
                {
                    columnMaxHeight = y;
                    break;
                }
            }

            if (columnMaxHeight > maxHeight)
            {
                maxHeight = columnMaxHeight;
            }
        }

        return maxHeight;
    }

    private float CalculateDangerPenalty(int towerHeight)
    {
        RectInt bounds = boardpc.Bounds;
        int distanceFromTop = bounds.yMax - towerHeight;

        if (distanceFromTop <= 5)
            return -1000f; // Очень близко к верху - огромный штраф
        else if (distanceFromTop <= 10)
            return -200f;  // Близко к верху - большой штраф
        else if (distanceFromTop <= 15)
            return -50f;   // Средняя опасность

        return 0f; // Безопасная высота
    }
    private bool IsWellBeingFilled(int column, int wellDepth, HashSet<Vector2Int> simulatedCells)
    {
        int filledCells = 0;

        for (int y = boardpc.boardSize.y - 1; y >= 0; y--)
        {
            Vector3Int pos = new Vector3Int(
                column + boardpc.Bounds.xMin,
                y + boardpc.Bounds.yMin,
                0
            );

            if (simulatedCells.Contains((Vector2Int)pos))
            {
                filledCells++;
            }
            else if (boardpc.tilemap.HasTile(pos))
            {
                break; // Достигли дна колодца
            }
        }

        return filledCells > 0 && filledCells <= wellDepth;
    }
    private float EvaluateNewWellPotential(bool[,] occupied, Vector3Int piecePosition)
    {
        float score = 0f;
        RectInt bounds = boardpc.Bounds;

        // Анализируем как текущая фигура создает новые колодцы
        foreach (var cell in cells)
        {
            Vector3Int worldPos = cell + piecePosition;
            int column = worldPos.x - bounds.xMin;

            // Проверяем создает ли фигура новые колодцы по бокам
            if (column > 0)
            {
                score += EvaluateSideWellCreation(occupied, column - 1, worldPos.y);
            }
            if (column < boardpc.boardSize.x - 1)
            {
                score += EvaluateSideWellCreation(occupied, column + 1, worldPos.y);
            }
        }

        return score;
    }

    private float EvaluateSideWellCreation(bool[,] occupied, int sideColumn, int pieceY)
    {
        float score = 0f;

        // Проверяем создает ли фигура хороший колодец сбоку
        bool createsGoodWell = true;
        int emptySpacesBelow = 0;

        for (int y = pieceY; y >= boardpc.Bounds.yMin; y--)
        {
            if (!occupied[sideColumn, y - boardpc.Bounds.yMin])
            {
                emptySpacesBelow++;
            }
            else
            {
                break;
            }
        }

        // Колодец хорош если есть 2-4 пустых клетки под ним
        if (emptySpacesBelow >= 2 && emptySpacesBelow <= 4)
        {
            score += emptySpacesBelow * 10f;
        }

        return score;
    }
    private float CalculateIWellBonus(HashSet<Vector2Int> simulatedCells)
    {
        float bonus = 0f;

        // Проверяем является ли текущая фигура I-фигурой
        if (data.tetromino == Tetromino.I)
        {
            // I-фигура идеальна для заполнения колодцев
            foreach (var cell in simulatedCells)
            {
                // Проверяем находится ли I-фигура в позиции где она может очистить несколько линий
                if (IsIInWellPosition(simulatedCells, cell))
                {
                    bonus += 100f; // Большой бонус за размещение I-фигуры в колодце
                    break;
                }
            }
        }

        return bonus;
    }

    private bool IsIInWellPosition(HashSet<Vector2Int> simulatedCells, Vector2Int cell)
    {
        // I-фигура в хорошей позиции если она вертикальная и окружена с двух сторон
        bool hasLeftNeighbor = simulatedCells.Contains(new Vector2Int(cell.x - 1, cell.y));
        bool hasRightNeighbor = simulatedCells.Contains(new Vector2Int(cell.x + 1, cell.y));

        // Или горизонтальная и может очистить 4 линии
        bool hasTopNeighbor = simulatedCells.Contains(new Vector2Int(cell.x, cell.y + 1));
        bool hasBottomNeighbor = simulatedCells.Contains(new Vector2Int(cell.x, cell.y - 1));

        return (hasLeftNeighbor && hasRightNeighbor) || (hasTopNeighbor && hasBottomNeighbor);
    }
    private int CountPotentialLinesCleared(HashSet<Vector2Int> simulatedCells)
    {
        int linesCleared = 0;
        HashSet<int> affectedRows = new HashSet<int>();

        // Находим все строки, которые затрагивает фигура
        foreach (var cell in simulatedCells)
        {
            affectedRows.Add(cell.y);
        }

        // Проверяем каждую затронутую строку
        foreach (int y in affectedRows)
        {
            if (y < boardpc.Bounds.yMin || y >= boardpc.Bounds.yMax) continue;

            bool lineFull = true;
            for (int x = boardpc.Bounds.xMin; x < boardpc.Bounds.xMax; x++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (!boardpc.tilemap.HasTile(pos) && !simulatedCells.Contains((Vector2Int)pos))
                {
                    lineFull = false;
                    break;
                }
            }

            if (lineFull) linesCleared++;
        }

        return linesCleared;
    }

    private float CalculateEdgeFillScore(HashSet<Vector2Int> simulatedCells, Vector3Int position)
    {
        float score = 0f;

        // Бонус за заполнение левого и правого краев
        foreach (var cell in simulatedCells)
        {
            // Левый край
            if (cell.x == boardpc.Bounds.xMin)
            {
                score += 15f;
            }
            // Правый край
            else if (cell.x == boardpc.Bounds.xMax - 1)
            {
                score += 15f;
            }
            // Углы - дополнительный бонус
            if ((cell.x == boardpc.Bounds.xMin && cell.y == boardpc.Bounds.yMin) ||
                (cell.x == boardpc.Bounds.xMax - 1 && cell.y == boardpc.Bounds.yMin))
            {
                score += 25f;
            }
        }

        return score;
    }

    private int CountPotentialHoles(HashSet<Vector2Int> simulatedCells)
    {
        int holes = 0;
        bool[,] occupied = new bool[boardpc.boardSize.x, boardpc.boardSize.y];

        // Заполняем карту занятых клеток
        for (int x = 0; x < boardpc.boardSize.x; x++)
        {
            for (int y = 0; y < boardpc.boardSize.y; y++)
            {
                Vector3Int pos = new Vector3Int(
                    x + boardpc.Bounds.xMin,
                    y + boardpc.Bounds.yMin,
                    0
                );
                occupied[x, y] = boardpc.tilemap.HasTile(pos) ||
                                 simulatedCells.Contains((Vector2Int)pos);
            }
        }

        // Ищем дырки (пустые клетки с занятыми сверху)
        for (int x = 0; x < boardpc.boardSize.x; x++)
        {
            bool foundSolid = false;
            for (int y = boardpc.boardSize.y - 1; y >= 0; y--)
            {
                if (occupied[x, y])
                {
                    foundSolid = true;
                }
                else if (foundSolid && !occupied[x, y])
                {
                    holes++;
                }
            }
        }

        return holes;
    }

    private int CalculateSurfaceRoughness(HashSet<Vector2Int> simulatedCells)
    {
        int[] heightMap = new int[boardpc.boardSize.x];

        // Строим карту высот
        for (int x = 0; x < boardpc.boardSize.x; x++)
        {
            heightMap[x] = boardpc.Bounds.yMin;
            for (int y = boardpc.boardSize.y - 1; y >= 0; y--)
            {
                Vector3Int pos = new Vector3Int(
                    x + boardpc.Bounds.xMin,
                    y + boardpc.Bounds.yMin,
                    0
                );
                if (boardpc.tilemap.HasTile(pos) || simulatedCells.Contains((Vector2Int)pos))
                {
                    heightMap[x] = y + boardpc.Bounds.yMin;
                    break;
                }
            }
        }

        // Считаем перепады высот
        int roughness = 0;
        for (int x = 1; x < boardpc.boardSize.x; x++)
        {
            roughness += Mathf.Abs(heightMap[x] - heightMap[x - 1]);
        }

        return roughness;
    }

    private float CalculateProblemZoneScore(HashSet<Vector2Int> simulatedCells)
    {
        float score = 0f;

        // Анализируем текущее поле для выявления проблемных зон
        for (int x = boardpc.Bounds.xMin; x < boardpc.Bounds.xMax; x++)
        {
            for (int y = boardpc.Bounds.yMin; y < boardpc.Bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                // Ищем одинокие клетки, которые нужно заполнить
                if (boardpc.tilemap.HasTile(pos) &&
                    !boardpc.tilemap.HasTile(new Vector3Int(x, y + 1, 0)) &&
                    !simulatedCells.Contains(new Vector2Int(x, y + 1)))
                {
                    // Проверяем, заполняет ли текущая фигура эту зону
                    if (simulatedCells.Contains(new Vector2Int(x, y + 1)))
                    {
                        score += 30f; // Большой бонус за заполнение проблемной зоны
                    }
                }
            }
        }

        return score;
    }

    int rotateCount = 0;
    private void ExecuteBestMove(int targetRotation, Vector3Int targetPosition)
    {
        // 1. Поворот
        int rotationDiff = targetRotation - rotationIndex;
        //print(rotationDiff);
        if (Mathf.Clamp(rotationDiff, -1, 1) == -1)
        {
            rotationDiff = -rotationDiff;
        }
        //if (rotateCount > 6) { stepTime = Time.time + 0.24f; return; }
        if (rotationDiff != 0)
        {
            Rotate(Mathf.Clamp(rotationDiff, -1, 1));
            rotateCount++;
            return; // Даем один кадр на поворот
        }
        // 2. Горизонтальное движение
        int moveX = targetPosition.x - position.x;
        if (moveX != 0)
        {
            Move(new Vector2Int(Mathf.Clamp(moveX, -1, 1), 0)); stepTime = Time.time + 0.2f;
            //print(stepTime);
            return; // Даем один кадр на движение
        }

        // 3. Если уже на месте - ускоряем падение
        stepTime = Time.time + 0.24f; //print(" Быстро опускаем вниз"); // Быстро опускаем вниз
    }

    // Упрощенный метод Rotate
    private void Rotate(int direction)
    {
        if (direction == 0) return;

        int originalRotation = rotationIndex;
        Vector3Int originalPosition = position;
        rotationIndex = Wrap(rotationIndex + direction, 0, 4);

        // Сохраняем оригинальные клетки
        Vector3Int[] originalCells = new Vector3Int[cells.Length];
        Array.Copy(cells, originalCells, cells.Length);

        // Применяем поворот ко всем клеткам
        for (int i = 0; i < cells.Length; i++)
        {
            Vector3 cell = cells[i];
            if (direction > 0)
            {
                // Поворот по часовой: (x, y) → (y, -x)
                cells[i] = new Vector3Int(
                    Mathf.RoundToInt(cell.y),
                    Mathf.RoundToInt(-cell.x),
                    0
                );
            }
            else
            {
                // Поворот против часовой: (x, y) → (-y, x)
                cells[i] = new Vector3Int(
                    Mathf.RoundToInt(-cell.y),
                    Mathf.RoundToInt(cell.x),
                    0
                );
            }
        }

        // Пытаемся найти валидную позицию для повернутой фигуры
        if (!TestPosition())
        {
            // Пробуем сдвинуть фигуру чтобы она вошла в границы
            Vector3Int correctedPosition = TryFindValidPosition(originalPosition);

            if (correctedPosition != originalPosition)
            {
                position = correctedPosition;
            }
            else
            {
                // Если не нашли валидную позицию - откатываем поворот
                rotationIndex = originalRotation;
                Array.Copy(originalCells, cells, cells.Length);
            }
        }
    }
    private Vector3Int TryFindValidPosition(Vector3Int originalPos)
    {
        RectInt bounds = boardpc.Bounds;

        // Пробуем разные смещения чтобы найти валидную позицию
        Vector3Int[] offsets = new Vector3Int[]
        {
        Vector3Int.zero,        // Исходная позиция
        Vector3Int.left,        // Влево
        Vector3Int.right,       // Вправо
        Vector3Int.left * 2,    // Дважды влево
        Vector3Int.right * 2,   // Дважды вправо
        Vector3Int.up,          // Вверх (редко, но может помочь)
        Vector3Int.down         // Вниз
        };

        foreach (var offset in offsets)
        {
            Vector3Int testPosition = originalPos + offset;

            if (boardpc.IsValidPosition(this, testPosition))
            {
                //Debug.Log($"Поворот скорректирован: {originalPos} → {testPosition}");
                return testPosition;
            }
        }

        // Если не нашли валидную позицию - возвращаем оригинал
        return originalPos;
    }
    private Vector3Int TryFindValidPositionI(Vector3Int originalPos)
    {
        RectInt bounds = boardpc.Bounds;

        // Особые смещения для I-фигуры (она длинная)
        List<Vector3Int> offsets = new List<Vector3Int>
        {
            Vector3Int.zero,        // Исходная позиция
            Vector3Int.left,        // Влево
            Vector3Int.right,       // Вправо
            Vector3Int.left * 2,    // Дважды влево
            Vector3Int.right * 2,   // Дважды вправо
        };

        // Для I-фигуры добавляем больше вариантов смещения
        if (data.tetromino == Tetromino.I)
        {
            offsets.Add(Vector3Int.left * 3);
            offsets.Add(Vector3Int.right * 3);
        }

        // Также пробуем небольшие смещения вверх/вниз
        offsets.Add(Vector3Int.up);
        offsets.Add(Vector3Int.down);

        foreach (var offset in offsets)
        {
            Vector3Int testPosition = originalPos + offset;

            if (boardpc.IsValidPosition(this, testPosition))
            {
                Debug.Log($"Поворот скорректирован для {data.tetromino}: {originalPos} → {testPosition}");
                return testPosition;
            }
        }

        return originalPos;
    }
    private bool TestWallKicks(int rotationIndex, int rotationDirection)
    {
        int wallKickIndex = GetWallKickIndex(rotationIndex, rotationDirection);

        for (int i = 0; i < data.wallKicks.GetLength(1); i++)
        {
            Vector2Int translation = data.wallKicks[wallKickIndex, i];

            if (Move(translation))
            {
                return true;
            }
        }

        return false;
    }
    private int GetWallKickIndex(int rotationIndex, int rotationDirection)
    {
        int wallKickIndex = rotationIndex * 2;

        if (rotationDirection < 0)
        {
            wallKickIndex--;
        }

        return Wrap(wallKickIndex, 0, data.wallKicks.GetLength(0));
    }
    private void ApplyRotationMatrix(int direction)
    {
        float[] matrix = Data.RotationMatrix;

        // Rotate all of the cells using the rotation matrix
        for (int i = 0; i < cells.Length; i++)
        {
            Vector3 cell = cells[i];

            int x, y;

            switch (data.tetromino)
            {
                case Tetromino.I:
                case Tetromino.O:
                    // "I" and "O" are rotated from an offset center point
                    cell.x -= 0.5f;
                    cell.y -= 0.5f;
                    x = Mathf.CeilToInt((cell.x * matrix[0] * direction) + (cell.y * matrix[1] * direction));
                    y = Mathf.CeilToInt((cell.x * matrix[2] * direction) + (cell.y * matrix[3] * direction));
                    break;

                default:
                    x = Mathf.RoundToInt((cell.x * matrix[0] * direction) + (cell.y * matrix[1] * direction));
                    y = Mathf.RoundToInt((cell.x * matrix[2] * direction) + (cell.y * matrix[3] * direction));
                    break;
            }

            cells[i] = new Vector3Int(x, y, 0);
        }
    }

    private bool TestPosition()
    {
        return boardpc.IsValidPosition(this, position);
    }
    private int Wrap(int input, int min, int max)
    {
        if (input < min)
        {
            return max - (min - input) % (max - min);
        }
        else
        {
            return min + (input - min) % (max - min);
        }
    }

    private void Step()
    {
        stepTime = Time.time + stepDelay; // Используем текущий stepDelay

        if (!Move(Vector2Int.down))
        {
            if (lockTime >= lockDelay)
            {
                Lock();
            }
        }
        else
        {
            lockTime = 0f;
        }
    }
    private System.Collections.IEnumerator SafeLock()
    {
        // Очищаем текущую позицию
        boardpc.Clear(this);
        yield return new WaitForEndOfFrame();

        // Фиксируем фигуру
        boardpc.Set(this);
        yield return new WaitForEndOfFrame();

        // Очищаем линии
        boardpc.ClearLines();
        yield return new WaitForEndOfFrame();

        // Спавним новую фигуру
        boardpc.SpawnPiece();
    }
    public void hrd()
    {
        //stepDelay = 0.05f;
        HardDrop();
    }
    private void HardDrop()
    {
        // Вычисляем самую нижнюю возможную позицию
        Vector3Int finalPosition = CalculateDropPosition();

        // Телепортируем фигуру сразу на дно
        position = finalPosition;

        Lock();
    }

    private Vector3Int CalculateDropPosition()
    {
        RectInt bounds = boardpc.Bounds;
        Vector3Int dropPosition = position;
        int minDropY = bounds.yMin;

        // Для каждой клетки фигуры находим минимальную высоту падения
        foreach (var cell in cells)
        {
            Vector3Int worldCell = cell + position;
            int column = worldCell.x;

            // Получаем высоту колонки (самую верхнюю занятую клетку)
            int columnHeight = boardpc.GetColumnHeight(column);

            // Вычисляем насколько можно опустить эту клетку
            int dropDistance = worldCell.y - (columnHeight + 1);

            if (dropDistance < minDropY - position.y)
            {
                minDropY = position.y - dropDistance;
            }
        }

        // Учитываем границы поля
        int lowestCellY = GetLowestCellY();
        int finalY = Mathf.Max(minDropY, bounds.yMin - lowestCellY);

        return new Vector3Int(position.x, finalY, position.z);
    }

    private int GetLowestCellY()
    {
        int minY = 0;
        foreach (var cell in cells)
        {
            if (cell.y < minY)
            {
                minY = cell.y;
            }
        }
        return minY;
    }
    private void Lock()
    {
        
        rotateCount = 0;
        boardpc.Set(this);
        int linesCleared =
            boardpc.ClearLines();
        AddScore(linesCleared); 
        stepDelay = boardpc.speedLevels[boardpc.currentSpeedLevel].stepDelay;
        // Уведомляем BoardPC о размещенной фигуре
        //boardpc.PiecePlaced();
        //boardpc.AfterLock();
        boardpc.SpawnPiece();
        
    }
    private void AddScore(int linesCleared)
    {
        int baseScore = 0;

        // Базовые очки за линии
        switch (linesCleared)
        {
            case 1: baseScore = singleLineScore; break;
            case 2: baseScore = doubleLineScore; break;
            case 3: baseScore = tripleLineScore; break;
            case 4: baseScore = tetrisScore; break;
        }

        // Очки за ускоренное падение
        int softDropPoints = softDropCounter * softDropScore;

        // Множитель сложности
        int multiplier = boardpc.difficultyLevels[boardpc.currentDifficulty].scoreMultiplier;

        // Итоговые очки
        int totalScore = (baseScore + softDropPoints) * multiplier;

        boardpc.score += totalScore;
        boardpc.linesCleared += linesCleared;

        // Сбрасываем счетчик мягкого падения
        softDropCounter = 0;

        UpdateScoreUI();
    }
    //[SerializeField] private Text scoreText;
    //[SerializeField] private Text levelText;
    //[SerializeField] private Text ppmText;
    private void UpdateScoreUI()
    {
        // Обновление интерфейса
        //scoreText.text = $"очки: {boardpc.score}";
        //levelText.text = $"Сложность: " + boardpc.difficultyLevels[boardpc.currentDifficulty].name;
        //ppmText.text = $"PPM: {Mathf.RoundToInt(boardpc.piecesPlaced / (boardpc.gameTime / 60f))}";
    }
    // В классе PiecePc добавьте метод для смещения вверх
    public void ShiftUp()
    {
        position += new Vector3Int(0, 1, 0);

        // Проверяем, не вышла ли фигура за границы
        if (!boardpc.IsValidPosition(this, position))
        {
            // Если вышла - опускаем обратно
            position += new Vector3Int(0, -1, 0);
        }
    }
    float oldmoveTime = 0f;
    private bool moved2(Vector2Int translation)
    {
        Vector3Int newPosition = position;
        newPosition.x += translation.x;
        newPosition.y += translation.y;

        bool valid = boardpc.IsValidPosition(this, newPosition);
        //print(valid);
        if (valid)
        {
            position = newPosition;
            moveTime = Time.time + 1f;
            lockTime = 0f;
        }
        oldmoveTime = moveTime;
        return valid;
    }
    private bool Move(Vector2Int translation)
    {
        Vector3Int newPosition = position;
        newPosition.x += translation.x;
        newPosition.y += translation.y;

        bool valid = boardpc.IsValidPosition(this, newPosition);

        if (valid)
        {
            position = newPosition;
            moveTime = Time.time + moveDelay;
            lockTime = 0f;
        }

        return valid;
    }
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        // Рисуем границы поля
        RectInt bounds = boardpc.Bounds;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(new Vector3(bounds.center.x, bounds.center.y, 0),
                            new Vector3(bounds.size.x, bounds.size.y, 0));

        // Рисуем клетки фигуры
        Gizmos.color = Color.green;
        foreach (var cell in cells)
        {
            Vector3 worldPos = boardpc.tilemap.CellToWorld(cell + position) + new Vector3(0.5f, 0.5f, 0);
            Gizmos.DrawWireCube(worldPos, Vector3.one * 0.8f);
        }
    }
}