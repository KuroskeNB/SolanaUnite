using UnityEngine;
using Photon.Pun;

public class PlayerSpawner : MonoBehaviour
{

    public GameObject player;
    public GameObject gameManager;
    public float minX, minZ,maxX,maxZ,Y;
    // Start is called before the first frame update
    void Start()
    {
        if (PhotonNetwork.IsConnectedAndReady && PhotonNetwork.InRoom)
        {
        //      if(GameManager.Instance==null)
        //    PhotonNetwork.Instantiate(gameManager.name, new Vector3(0,0,0), Quaternion.identity);
           if(GameManager.Instance.player1==null || GameManager.Instance.player2==null)
           {
            Vector3 randomPosition = new Vector3(Random.Range(minX, maxX), Y, Random.Range(minZ, maxZ));
           GameObject playerInst = PhotonNetwork.Instantiate(player.name, randomPosition, Quaternion.identity);
        //    if(GameManager.Instance)
        //    GameManager.Instance.RegisterPlayer(playerInst);
           }
        }
    }

    
}
