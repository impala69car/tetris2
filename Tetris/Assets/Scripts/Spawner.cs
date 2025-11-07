using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] tetrominoes;

    void Start()
    {
        SpawnRandom();
    }
    public void SpawnRandom()
    {
        int index = Random.Range(0, tetrominoes.Length);
        GameObject newTetromino = Instantiate(tetrominoes[index], transform.position, Quaternion.identity);
        /*print("tetromino:" + tetrominoes[index].name);
        if (!IsValidPosition(newTetromino.transform))
        {
            Debug.Log("Game Over!");
            Destroy(newTetromino);
            // Остановить игру или показать экран Game Over.
        }*/
        Debug.Log("Game start!");
    }

    bool IsValidPosition(Transform tetromino)
    {
        foreach (Transform block in tetromino)
        {
            Vector3 pos = GridManager.instance.RoundPosition(block.position);
            if (//!GridManager.instance.IsInsideGrid(pos) ||
                GridManager.instance.IsOccupied(pos))
            {
                return false;
            }
        }
        return true;
    }
}