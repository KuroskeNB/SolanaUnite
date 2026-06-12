using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    public TMP_Text player1score,player2score,gameNotificationsTxt;
    public Text resultTxt,notificationTxt;
    public Text betTxt,roundsToWinTxt,potentialGainTxt;
    public GameObject startPanel;
    // Start is called before the first frame update
    void Start()
    {
        if(GameManager.Instance)
        {
            player1score.text=GameManager.Instance.player1wins.ToString();
            player2score.text=GameManager.Instance.player2wins.ToString();
            if(betTxt)
            betTxt.text=$"Bet is:{(int)PhotonNetwork.CurrentRoom.CustomProperties["bet"]}";
            if(roundsToWinTxt)
            roundsToWinTxt.text=$"Rounds to win:{(int)PhotonNetwork.CurrentRoom.CustomProperties["RoundsToWin"]}";
            if(potentialGainTxt)
            potentialGainTxt.text=$"Potential gain is: {(int)PhotonNetwork.CurrentRoom.CustomProperties["bet"]*2}";

        }
    }

    public void UpdateScore(int score1, int score2)
    {
     player1score.text=score1.ToString();
     player2score.text=score2.ToString();
    }

    [PunRPC]
    public void Lost()
    {
      resultTxt.enabled=true;
      resultTxt.text="You lost!";
    }
    
    public void Notify(string notification)
    {
        Debug.Log("notify");
        notificationTxt.text=notification;
    }
    [PunRPC]
    public void GameNotify(string notification)
    {
        Debug.Log("gamenotify");
        if(gameNotificationsTxt)
        gameNotificationsTxt.text=notification;
    }

    [PunRPC]
    public void NotifyRemote(string notification)
    {
        notificationTxt.text = notification;
    }
}
