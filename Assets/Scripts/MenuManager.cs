using UnityEngine;
using UnityEngine.UI;
using Photon.Realtime;
using Photon.Pun;
using ExitGames.Client.Photon;
public class MenuManager : MonoBehaviourPunCallbacks
{
    public InputField createInput, joinInput;

    public void CreateRoom()
    {
        RoomOptions roomOptions = new RoomOptions
        {
            MaxPlayers = 4, // Максимальное количество игроков
            CustomRoomProperties = new ExitGames.Client.Photon.Hashtable
            {
                { "bet", 25000000 }, // Добавляем ставку в свойства комнаты
                { "RoundsToWin", 5 }
            },
            CustomRoomPropertiesForLobby = new[] { "bet" } // Указываем, что свойство видно в лобби
        };
        PhotonNetwork.CreateRoom(createInput.text,roomOptions);
    }

    public void JoinRoom()
    {
        PhotonNetwork.JoinRoom(joinInput.text);
    }

    public override void OnJoinedRoom()
    {
        //PhotonNetwork.LoadLevel("Game");
    }
void Start()
{
    EnableMouseControl();
}
    void EnableMouseControl()
{
    Cursor.lockState = CursorLockMode.None; // Разблокировать курсор
    Cursor.visible = true; // Сделать курсор видимым
}
}
