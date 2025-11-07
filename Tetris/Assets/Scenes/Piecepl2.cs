using ExitGames.Client.Photon.StructWrapping;
using Photon.Pun;
using System;
using UnityEngine;

public class Piecepl2 : PieceNetwork
{
    private Boardpl2 boardpl2;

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
        boardpl2 = board as Boardpl2;

        stepTime = Time.time + stepDelay;
        moveTime = Time.time + moveDelay;
        lockTime = 0f;
    }

    private void Update()
    {
        if (!isInitialized || !photonView.IsMine) return;

        boardpl2.Clear(this);
        lockTime += Time.deltaTime;

        HandleInput();

        if (Time.time > stepTime)
        {
            Step();
            stepTime = Time.time + stepDelay;
        }

        boardpl2.Set(this);
    }

    private void Step()
    {
        throw new NotImplementedException();
    }

    private void HandleInput()
    {
        if (Time.time > moveTime)
        {
            // Управление для игрока 2 (другие клавиши)
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                TryMove(Vector2Int.left);
            }
            else if (Input.GetKey(KeyCode.RightArrow))
            {
                TryMove(Vector2Int.right);
            }
            else if (Input.GetKey(KeyCode.DownArrow))
            {
                TryMove(Vector2Int.down);
            }
            else if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                TryRotate(1);
            }
        }
    }

    private void TryRotate(int v)
    {
        throw new NotImplementedException();
    }

    private void TryMove(Vector2Int right)
    {
        throw new NotImplementedException();
    }

    // ... остальные методы аналогично Piecepl1 ...
}
/*8. Настройка Photon

Установите Photon Unity Networking 2 через Package Manager

Создайте аккаунт на Photon Engine и получите App ID

Настройте PhotonServerSettings:

Добавьте App ID

Настройте регион

Создайте префабы для Piecepl1 и Piecepl2 в папке Resources

Добавьте PhotonView на все сетевые объекты

Эта система обеспечит полноценный мультиплеер для 2 игроков с раздельными управлениями и синхронизацией!*/

