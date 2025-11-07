using Photon.Pun;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Boardpl1 : BoardNetwork
{
    public Tilemap tilemap { get; private set; }
    public Piecepl1 activePiece { get; private set; }

    public TetrominoData[] tetrominoes;
    public Vector2Int boardSize = new Vector2Int(10, 20);
    public Vector3Int spawnPosition = new Vector3Int(5, 18, 0);

    [Header("Player 1 Specific")]
    public Vector3 boardOffset = new Vector3(-6, 0, 0);

    protected override void Start()
    {
        base.Start();
        transform.position += boardOffset;

        tilemap = GetComponentInChildren<Tilemap>();
        InitializeTetrominoes();
    }

    protected override void InitializeGame()
    {
        base.InitializeGame();
        playerNumber = 1;

        if (photonView.IsMine)
        {
            SpawnPiece();
        }
    }

    private void InitializeTetrominoes()
    {
        for (int i = 0; i < tetrominoes.Length; i++)
        {
            tetrominoes[i].Initialize();
        }
    }

    public void SpawnPiece()
    {
        if (!isGameStarted || !photonView.IsMine) return;

        int random = Random.Range(0, tetrominoes.Length);
        TetrominoData data = tetrominoes[random];

        GameObject pieceObject = PhotonNetwork.Instantiate("Piecepl1", Vector3.zero, Quaternion.identity);
        activePiece = pieceObject.GetComponent<Piecepl1>();

        if (activePiece != null)
        {
            activePiece.Initialize(this, spawnPosition, data);
            activePiece.photonView.RPC("RPCInitialize", RpcTarget.Others, spawnPosition, random);
        }
    }

    [PunRPC]
    public void RPCAddGarbageLines(int linesToAdd)
    {
        // Добавление мусорных линий от другого игрока
        if (photonView.IsMine)
        {
            for (int i = 0; i < linesToAdd; i++)
            {
                AddGarbageLine();
            }
        }
    }

    private void AddGarbageLine()
    {
        // Реализация добавления мусорной линии
        // Сдвиг всех линий вверх и добавление линии с дыркой
    }

    public void SendGarbageToOpponent(int lines)
    {
        if (PhotonNetwork.IsConnected && photonView.IsMine)
        {
            photonView.RPC("RPCAddGarbageLines", RpcTarget.Others, lines);
        }
    }

    protected override string SerializeGameState()
    {
        // Сериализация состояния доски для синхронизации
        return JsonUtility.ToJson(new GameStateData());
    }

    internal void Clear(Piecepl1 piecepl1)
    {
        throw new System.NotImplementedException();
    }

    internal void Set(Piecepl1 piecepl1)
    {
        throw new System.NotImplementedException();
    }

    internal bool IsValidPosition(Piecepl1 piecepl1, Vector3Int newPosition)
    {
        throw new System.NotImplementedException();
    }

    internal int ClearLines()
    {
        throw new System.NotImplementedException();
    }

    [System.Serializable]
    private class GameStateData
    {
        // Данные для синхронизации
    }
}