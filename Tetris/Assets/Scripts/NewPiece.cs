using System;
using UnityEngine;

public class NewPiece : MonoBehaviour
{
    public Board boardpc { get; private set; }
    public Piece activePiece { get; private set; }
    public void Initialize(Board board, Piece piece)
    {
        this.boardpc = board;
        this.activePiece = piece;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Initialize(GetComponent<Board>(), GetComponent<Piece>());
    }

    // Update is called once per frame
    void Update()
    {

    }
    // √де-то в вашем коде, например при достижении определенного счета
    public void OnScoreReached()
    {
        // ƒобавл€ем новую строку снизу
        boardpc.AddRowAndUpdate();

        // ѕоднимаем активную фигуру
        if (activePiece != null)
        {
            //activePiece.ShiftUp();
        }

    }

    private void GameOver()
    {
        throw new NotImplementedException();
    }
}
