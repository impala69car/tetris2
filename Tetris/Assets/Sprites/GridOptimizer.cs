using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Grid))]
[RequireComponent(typeof(Tilemap))]
public class GridOptimizer : MonoBehaviour
{
    private Grid grid;
    private Tilemap tilemap;
    private BoundsInt previousBounds;

    private void Awake()
    {
        grid = GetComponent<Grid>();
        tilemap = GetComponent<Tilemap>();

        InitializeGrid();
    }

    private void InitializeGrid()
    {
        if (grid != null)
        {
            // Явная настройка Grid
            grid.cellSize = Vector3.one;
            grid.cellGap = Vector3.zero;
            grid.cellLayout = GridLayout.CellLayout.Rectangle;

            // Принудительное обновление трансформа
            grid.transform.hasChanged = false;
        }

        if (tilemap != null)
        {
            // Настройка Tilemap
            tilemap.ClearAllTiles();
            tilemap.CompressBounds();
            tilemap.RefreshAllTiles();

            // Запоминаем начальные границы
            previousBounds = tilemap.cellBounds;
        }
    }

    private void LateUpdate()
    {
        // Проверяем изменения в Tilemap
        if (tilemap != null)
        {
            BoundsInt currentBounds = tilemap.cellBounds;

            // Если границы изменились - принудительно обновляем
            if (!currentBounds.Equals(previousBounds))
            {
                tilemap.CompressBounds();
                tilemap.RefreshAllTiles();
                previousBounds = currentBounds;
            }
        }
    }

    [ContextMenu("Force Refresh Grid")]
    public void ForceRefreshGrid()
    {
        if (grid != null)
        {
            // Переинициализация Grid
            grid.enabled = false;
            grid.enabled = true;
        }

        if (tilemap != null)
        {
            tilemap.ClearAllTiles();
            tilemap.CompressBounds();
            tilemap.RefreshAllTiles();

            // Обновление коллайдеров
            TilemapCollider2D collider = tilemap.GetComponent<TilemapCollider2D>();
            if (collider != null)
            {
                collider.ProcessTilemapChanges();
            }
        }
    }
}