using Photon.Pun;
using UnityEngine;

public abstract class PieceNetwork : MonoBehaviourPun
{
    public BoardNetwork board { get; protected set; }
    public TetrominoData data { get; protected set; }
    public Vector3Int[] cells { get; protected set; }
    public Vector3Int position { get; protected set; }
    public int rotationIndex { get; protected set; }

    protected bool isInitialized = false;

    [PunRPC]
    public void RPCInitialize(Vector3Int spawnPos, int tetrominoIndex)
    {
        if (board != null)
        {
            //Initialize(board, spawnPos, board.tetrominoes[tetrominoIndex]);
        }
    }
    public virtual void Initialize(BoardNetwork board, Vector3Int position, TetrominoData data)
    {
        this.board = board;
        this.data = data;
        this.position = position;
        this.rotationIndex = 0;

        if (cells == null)
        {
            cells = new Vector3Int[data.cells.Length];
        }

        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = (Vector3Int)data.cells[i];
        }

        isInitialized = true;
    }

    [PunRPC]
    protected void RPCMove(Vector3Int newPosition)
    {
        if (!photonView.IsMine) return;
        position = newPosition;
    }

    [PunRPC]
    protected void RPCRotate(int newRotation)
    {
        if (!photonView.IsMine) return;
        rotationIndex = newRotation;
    }

    protected void SendMoveToNetwork(Vector3Int newPosition)
    {
        if (PhotonNetwork.IsConnected && photonView.IsMine)
        {
            photonView.RPC("RPCMove", RpcTarget.Others, newPosition);
        }
    }

    protected void SendRotationToNetwork(int newRotation)
    {
        if (PhotonNetwork.IsConnected && photonView.IsMine)
        {
            photonView.RPC("RPCRotate", RpcTarget.Others, newRotation);
        }
    }
}