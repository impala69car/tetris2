using Photon.Pun;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Boardpl2 : BoardNetwork
{
    public Tilemap tilemap { get; private set; }
    public Piecepl2 activePiece { get; private set; }

    public TetrominoData[] tetrominoes;
    public Vector2Int boardSize = new Vector2Int(10, 20);
    public Vector3Int spawnPosition = new Vector3Int(5, 18, 0);

    [Header("Player 2 Specific")]
    public Vector3 boardOffset = new Vector3(6, 0, 0);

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
        playerNumber = 2;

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

        GameObject pieceObject = PhotonNetwork.Instantiate("Piecepl2", Vector3.zero, Quaternion.identity);
        activePiece = pieceObject.GetComponent<Piecepl2>();

        if (activePiece != null)
        {
            activePiece.Initialize(this, spawnPosition, data);
            activePiece.photonView.RPC("RPCInitialize", RpcTarget.Others, spawnPosition, random);
        }
    }

    internal void Set(Piecepl2 piecepl2)
    {
        throw new System.NotImplementedException();
    }

    internal void Clear(Piecepl2 piecepl2)
    {
        throw new System.NotImplementedException();
    }

    protected override string SerializeGameState()
    {
        throw new System.NotImplementedException();
    }

    // ... остальные методы аналогично Boardpl1 ...
}