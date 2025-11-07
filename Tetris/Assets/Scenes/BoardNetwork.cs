using Photon.Pun;
using UnityEngine;

public abstract class BoardNetwork : MonoBehaviourPun
{
    [Header("Network Settings")]
    public int playerNumber;
    protected bool isGameStarted = false;
    internal object tetrominoes;

    protected virtual void Start()
    {
        // Ждем пока оба игрока подключатся
        //if (PhotonNetwork.CurrentRoom.PlayerCount == 2)
        //{
        //    InitializeGame();
        //}
    }

    protected virtual void InitializeGame()
    {
        isGameStarted = true;
        Debug.Log($"Game started for Player {playerNumber}");
    }

    [PunRPC]
    protected void RPCSyncGameState(string gameStateData)
    {
        // Синхронизация состояния игры между игроками
        if (!photonView.IsMine) return;
        // Десериализация и применение состояния игры
    }

    [PunRPC]
    protected void RPCGameOver(int losingPlayer)
    {
        // Обработка окончания игры
        if (losingPlayer == playerNumber)
        {
            Debug.Log($"Player {playerNumber} lost!");
        }
    }

    protected void SendGameState()
    {
        if (PhotonNetwork.IsConnected && photonView.IsMine)
        {
            string gameState = SerializeGameState();
            photonView.RPC("RPCSyncGameState", RpcTarget.Others, gameState);
        }
    }

    protected abstract string SerializeGameState();
}