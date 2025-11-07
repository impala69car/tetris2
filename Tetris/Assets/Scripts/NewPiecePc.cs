using System;
using UnityEngine;

public class NewPiecePc : MonoBehaviour
{
    public BoardPC boardpc { get; private set; }
    public PiecePc activePiece {  get; private set; }
    public void Initialize(BoardPC board,PiecePc piece)
    {
        this.boardpc = board;
        this.activePiece = piece;
    }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Initialize(GetComponent<BoardPC>(), GetComponent<PiecePc>());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // √де-то в вашем коде, например при достижении определенного счета
    public void OnScoreReached()
    {
        // ƒобавл€ем новую строку снизу
        boardpc.AddNewRowAndShiftUp();

        // ѕоднимаем активную фигуру
        if (activePiece != null)
        {
            activePiece.ShiftUp();
        }

    }

    private void GameOver()
    {
        throw new NotImplementedException();
    }
}
   