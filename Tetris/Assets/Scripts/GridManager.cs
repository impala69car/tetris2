using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager instance;

    public int width = 10;
    public int height = 20;
    public Transform[,] grid;

    void Awake()
    {
        instance = this;
        grid = new Transform[width, height];
    }

    public void CheckLines()
    {
        for (int y = height - 1; y >= 0; y--)
        {
            if (IsLineFull(y))
            {
                DeleteLine(y);
                MoveLinesDown(y);
            }
        }
    }

    bool IsLineFull(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] == null)
            {
                return false;
            }
        }
        return true;
    }
    public bool IsInsideGrid(Vector3 pos)
    {
        return (
            pos.x >= 0 && pos.x < width &&  // Проверка по X
            pos.y >= 0                      // Проверка по Y (можно добавить && pos.y < height)
        );
    }
    public bool IsOccupied(Vector3 pos)
    {
        int x = (int)pos.x;
        int y = (int)pos.y;

        // Проверяем, не выходит ли позиция за границы массива
        if (x < 0 || x >= width || y < 0 || y >= height)
        {
            return true; // Выход за границу = условно "занято"
        }

        return grid[x, y] != null;
    }
    void DeleteLine(int y)
    {
        for (int x = 0; x < width; x++)
        {
            Destroy(grid[x, y].gameObject);
            grid[x, y] = null;
        }
    }
    public Vector3 RoundPosition(Vector3 pos)
    {
        return new Vector3(
            Mathf.Round(pos.x), // Округляем X
            Mathf.Round(pos.y), // Округляем Y
            0                  // Z не учитываем (2D-игра)
        );
    }
    void MoveLinesDown(int startY)
    {
        for (int y = startY; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (grid[x, y] != null)
                {
                    grid[x, y - 1] = grid[x, y];
                    grid[x, y] = null;
                    grid[x, y - 1].position += Vector3.down;
                }
            }
        }
    }
}