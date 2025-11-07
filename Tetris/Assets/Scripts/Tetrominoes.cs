using UnityEngine;

public class Tetrominoes : MonoBehaviour
{
    public float fallSpeed = 1f;
    private float lastFallTime = 0;

    void Update()
    {
        HandleInput();
        HandleFall();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            Move(Vector3.left);
        else if (Input.GetKeyDown(KeyCode.RightArrow))
            Move(Vector3.right);
        else if (Input.GetKeyDown(KeyCode.UpArrow))
            Rotate();
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            Move(Vector3.down);
    }

    void HandleFall()
    {
        if (Time.time - lastFallTime >= fallSpeed)
        {
            Move(Vector3.down);
            lastFallTime = Time.time;
        }
    }

    void Move(Vector3 direction)
    {
        ClearCurrentPositions();
        transform.position += direction;

        if (!IsValidPosition())
        {
            transform.position -= direction;
            if (direction == Vector3.down)
                PlaceTetromino();
        }

        UpdateGrid();
    }

    void Rotate()
    {
        ClearCurrentPositions();
        transform.Rotate(0, 0, -90);

        if (!IsValidPosition())
            transform.Rotate(0, 0, 90);

        UpdateGrid();
    }

    bool IsValidPosition()
    {
        foreach (Transform block in transform)
        {
            Vector3 pos = GridManager.instance.RoundPosition(block.position);

            // Если блок ниже сетки — фиксируем
            if (pos.y < 0)
                return false;

            // Если блок внутри сетки, но занят — тоже фиксируем
            if (pos.y >= 0 && GridManager.instance.IsOccupied(pos))
                return false;
        }
        return true;
    }

    void ClearCurrentPositions()
    {
        foreach (Transform block in transform)
        {
            Vector3 pos = GridManager.instance.RoundPosition(block.position);
            if (GridManager.instance.IsInsideGrid(pos))
                GridManager.instance.grid[(int)pos.x, (int)pos.y] = null;
        }
    }

    void UpdateGrid()
    {
        foreach (Transform block in transform)
        {
            Vector3 pos = GridManager.instance.RoundPosition(block.position);
            if (GridManager.instance.IsInsideGrid(pos))
                GridManager.instance.grid[(int)pos.x, (int)pos.y] = block;
        }
    }

    void PlaceTetromino()
    {
        // Помечаем фигуру как статичную
        enabled = false;

        // Проверяем линии
        GridManager.instance.CheckLines();

        // Спавним новую фигуру
        FindObjectOfType<Spawner>().SpawnRandom();
    }
}