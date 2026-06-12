using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Pun;
using Photon.Realtime;

public class LobbyListManager : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    public GameObject lobbyItemPrefab; // Префаб элемента списка
    public Transform contentParent; // Родительский объект для списка (Content в Scroll View)

    private Dictionary<string, GameObject> lobbyItems = new Dictionary<string, GameObject>();

    private void Start()
    {
        // Подключаемся к Photon
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.ConnectUsingSettings();
        }
    }

    public override void OnConnectedToMaster()
    {
        // Подключаемся к лобби
        PhotonNetwork.JoinLobby();
        Debug.Log("Connected to Master and joined Lobby.");
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        // Очистка старого списка
        foreach (var item in lobbyItems.Values)
        {
            Destroy(item);
        }
        lobbyItems.Clear();
 
        // Обновление списка лобби
        foreach (var room in roomList)
        {
            if (!room.RemovedFromList)
            {
                // Создаём новый элемент списка
                GameObject lobbyItem = Instantiate(lobbyItemPrefab, contentParent);
                lobbyItem.transform.localScale = Vector3.one;

                // Обновляем UI элемента
                var texts = lobbyItem.GetComponentsInChildren<TMP_Text>();
                texts[0].text = room.Name; // Название лобби
                texts[1].text = $"Bet: {room.CustomProperties["bet"] ?? "0"}"; // Ставка

                // Сохраняем элемент в словаре
                lobbyItems.Add(room.Name, lobbyItem);
            }
        }
    }

    public void JoinThisRoom(TMP_Text roomName)
    {
      PhotonNetwork.JoinRoom(roomName.text);
    }
    public override void OnJoinedRoom()
    {
        PhotonNetwork.LoadLevel("Game");
    }
}