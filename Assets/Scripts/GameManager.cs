using UnityEngine;
using Photon.Pun;
using System.Linq;
using ExitGames.Client.Photon;
using Photon.Realtime;
using Solana.Unity.Wallet;
using Solana.Unity.SDK;
//using System.Collections;
public class GameManager : MonoBehaviourPunCallbacks
{
    public static GameManager Instance;
    public Transform point1,point2;
    public GameObject player1;
    public GameObject player2;
    public Account gameAccount; // Приватный ключ эскроу существует только на мастер-клиенте и никогда не передаётся по сети
    public string gameAccountPubkey; // Публичный адрес эскроу — единственное, что нужно остальным клиентам
    private string account1,account2;
    public float gameBalance;
    public int player1wins,player2wins;
    private float nextPlayerScanTime;
    private bool playersPlaced;

    private void Awake()
    {
        // Создаём синглтон
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            if(PhotonNetwork.IsMasterClient)
            {
                gameAccount=new Account();
                gameAccountPubkey=gameAccount.PublicKey.ToString();
            }
        }
        else
        {
            if(player1wins>Instance.player1wins)
            Instance.player1wins=player1wins;
            if(player2wins>Instance.player2wins)
            Instance.player2wins=player2wins;
            Destroy(gameObject);
        }
    }

    public override void OnPlayerEnteredRoom(Photon.Realtime.Player newPlayer)
    {
        // Сообщаем новому клиенту публичный адрес эскроу
        if(PhotonNetwork.IsMasterClient && !string.IsNullOrEmpty(gameAccountPubkey))
        photonView.RPC("SetGameAccountPubkey", newPlayer, gameAccountPubkey);
    }
    
    [PunRPC]
    public void RestartGame(int callerID)
    {
        if(player1 == null || player2 == null) return;
        if (callerID == player1.GetPhotonView().ViewID)
    {
        player1wins++;
    }
    else if (callerID == player2.GetPhotonView().ViewID)
    {
        player2wins++;
    }

        photonView.RPC("SyncWins", RpcTarget.All, player1wins, player2wins);

    if (photonView != null)
    {
        photonView.RPC("RestartScene", RpcTarget.All); // Вызываем RPC для всех клиентов
       // RestartScene();
    }
     photonView.RPC("CheckForReward", RpcTarget.MasterClient);
    }
    [PunRPC]
    void CheckForReward()
    {
        if(player1wins>=(int)PhotonNetwork.CurrentRoom.CustomProperties["RoundsToWin"])
    {
        RewardWinner(player1);
    }
    else if(player2wins>=(int)PhotonNetwork.CurrentRoom.CustomProperties["RoundsToWin"])
    {
        player2.GetPhotonView().RPC("GameNotify",player2.GetPhotonView().Owner,"before reward");
        RewardWinner(player2);
        player2.GetPhotonView().RPC("GameNotify",player2.GetPhotonView().Owner,"after reward");
    }  
    }

    [PunRPC]
    void SyncWins(int p1wins, int p2wins)
    {
        player1wins = p1wins;
        player2wins = p2wins;
    }

    void Update()
    {
        // Сканируем сцену не чаще двух раз в секунду, пока не найдены оба игрока
        if((player1==null || player2 == null) && Time.time >= nextPlayerScanTime)
        {
            nextPlayerScanTime = Time.time + 0.5f;
            FindAllPlayerObjects();
        }
    }
     void FindAllPlayerObjects()
    {
        var allPlayers = FindObjectsOfType<PhotonView>()
            .Where(view => view.gameObject.GetComponent<Player>())
            .OrderBy(view => view.ViewID) // Сортируем по ViewID (одинаково на всех клиентах)
            .ToList();

        if (allPlayers.Count > 0) player1 = allPlayers[0].gameObject;
        if (allPlayers.Count > 1) player2 = allPlayers[1].gameObject;
        if(player1 && player2 && !playersPlaced && photonView != null)
    {
        playersPlaced = true;
        photonView.RPC("RestartScene", RpcTarget.All); // Расставляем игроков один раз, когда оба найдены
    }
    }

    public void RewardWinner(GameObject winner)
    {
        if(!winner) return;

        //calculate reward
        int twoBets=(int)PhotonNetwork.CurrentRoom.CustomProperties["bet"]*2;
        string playerNotification="";
        ulong reward = (ulong)(twoBets-(twoBets/100*5));

        string winnerKey=null;
        if(player1&& winner.GetPhotonView().ViewID==player1.GetPhotonView().ViewID)
        {
        winnerKey=account1;
        playerNotification+="player1 won";
        player2.GetPhotonView().RPC("NotifyRemote",player2.GetPhotonView().Owner,playerNotification); player1.GetPhotonView().RPC("NotifyRemote",player1.GetPhotonView().Owner,playerNotification);
        }
        if(player2&& winner.GetPhotonView().ViewID==player2.GetPhotonView().ViewID)
        {
        winnerKey=account2;
        playerNotification+="player2 won";
        player2.GetPhotonView().RPC("NotifyRemote",player2.GetPhotonView().Owner,playerNotification); player1.GetPhotonView().RPC("NotifyRemote",player1.GetPhotonView().Owner,playerNotification);
        }

        SolanaTransfer transfer = FindObjectOfType<SolanaTransfer>();
        if(gameAccount!=null&&transfer&&!string.IsNullOrEmpty(winnerKey))
        {
         _ = transfer.TransferSolDirect(gameAccount, winnerKey,reward,winner.GetPhotonView());
        }
        else
        {
            winner.GetComponent<PlayerUI>().gameNotificationsTxt.text="Winner wallet is not registered, payout skipped";
        }
    }


    [PunRPC]
    public void RestartScene()
    {
        Debug.Log("RestartScene");
        // Загружаем текущую сцену заново
        if(player1)
        {
        player1.transform.position=point1.position;
        player1.transform.rotation=point1.rotation;
        player1.GetComponent<PlayerUI>().UpdateScore(player1wins,player2wins);
        }
        if(player2)
        {
        player2.transform.position=point2.position;
        player2.transform.rotation=point2.rotation;
        player2.GetComponent<PlayerUI>().UpdateScore(player1wins,player2wins);
        }
    }

    // Регистрируем игрока в GameManager
    [PunRPC]
    public void RegisterPlayerAccount(int ID,string playerKey)
    {

       if(player1&&ID==player1.GetComponent<PhotonView>().ViewID)
       {
       account1=playerKey;
       }
       else if(player2&&ID==player2.GetComponent<PhotonView>().ViewID)
       {
       account2=playerKey;
       }

       if(player2)//client debug
       player2.GetPhotonView().RPC("NotifyRemote",player2.GetPhotonView().Owner,"in register");

       if(PhotonNetwork.IsMasterClient)//Sync accounts
       photonView.RPC("LoadAccountKeys",RpcTarget.Others,account1,account2);
    }

    [PunRPC]
    public void LoadAccountKeys(string account1key,string account2key)
    {
      account1=account1key;
      account2=account2key;
    }

    [PunRPC]
    public void SetGameAccountPubkey(string pubkey)
    {
      gameAccountPubkey=pubkey;
    }
    [PunRPC]
    public void RequestManagerAccount(PhotonMessageInfo info)
    {
        // Отправляем запросившему клиенту только публичный адрес — приватный ключ не покидает мастер-клиент
        if(!PhotonNetwork.IsMasterClient || string.IsNullOrEmpty(gameAccountPubkey)) return;
        photonView.RPC("SetGameAccountPubkey",info.Sender,gameAccountPubkey);
    }
}
