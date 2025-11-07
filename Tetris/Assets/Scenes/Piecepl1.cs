using ExitGames.Client.Photon.StructWrapping;
using Photon.Pun;
using System;
using UnityEngine;

public class Piecepl1 : PieceNetwork
{
    private Boardpl1 boardpl1;

    [Header("Movement Settings")]
    public float stepDelay = 1f;
    public float moveDelay = 0.1f;
    public float lockDelay = 0.5f;

    private float stepTime;
    private float moveTime;
    private float lockTime;

    public override void Initialize(BoardNetwork board, Vector3Int position, TetrominoData data)
    {
        base.Initialize(board, position, data);
        boardpl1 = board as Boardpl1;

        stepTime = Time.time + stepDelay;
        moveTime = Time.time + moveDelay;
        lockTime = 0f;
    }

    private void Update()
    {
        if (!isInitialized || !photonView.IsMine) return;

        boardpl1.Clear(this);
        lockTime += Time.deltaTime;

        HandleInput();

        if (Time.time > stepTime)
        {
            Step();
            stepTime = Time.time + stepDelay;
        }

        boardpl1.Set(this);
    }

    private void HandleInput()
    {
        if (Time.time > moveTime)
        {
            // Управление для игрока 1
            if (Input.GetKey(KeyCode.A))
            {
                TryMove(Vector2Int.left);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                TryMove(Vector2Int.right);
            }
            else if (Input.GetKey(KeyCode.S))
            {
                TryMove(Vector2Int.down);
            }
            else if (Input.GetKeyDown(KeyCode.W))
            {
                TryRotate(1);
            }
        }
    }

    private void TryMove(Vector2Int translation)
    {
        Vector3Int newPosition = position;
        newPosition.x += translation.x;
        newPosition.y += translation.y;

        if (boardpl1.IsValidPosition(this, newPosition))
        {
            position = newPosition;
            moveTime = Time.time + moveDelay;
            lockTime = 0f;
            SendMoveToNetwork(newPosition);
        }
    }

    private void TryRotate(int direction)
    {
        // Логика поворота
        SendRotationToNetwork(rotationIndex);
    }

    private void Step()
    {
        if (!TryMove2(Vector2Int.down))
        {
            if (lockTime >= lockDelay)
            {
                Lock();
            }
        }
    }
    private bool TryMove2(Vector2Int translation)
    {
        Vector3Int newPosition = position;
        newPosition.x += translation.x;
        newPosition.y += translation.y;
        bool valid = boardpl1.IsValidPosition(this, newPosition);
        if (boardpl1.IsValidPosition(this, newPosition))
        {
            position = newPosition;
            moveTime = Time.time + moveDelay;
            lockTime = 0f;
            SendMoveToNetwork(newPosition);
        }
        return valid;
    }

    private void Lock()
    {
        boardpl1.Set(this);
        int linesCleared = boardpl1.ClearLines();

        if (linesCleared > 0)
        {
            // Отправляем мусор противнику
            boardpl1.SendGarbageToOpponent(linesCleared);
        }

        boardpl1.SpawnPiece();
        PhotonNetwork.Destroy(gameObject);
    }
}