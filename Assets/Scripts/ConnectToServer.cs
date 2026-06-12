using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;
using Solana.Unity.SDK;

public class ConnectToServer : MonoBehaviourPunCallbacks
{
    public WalletBase wallet;
    // Start is called before the first frame update
    void Start()
    {
        PhotonNetwork.ConnectUsingSettings();
    }
    public override void OnConnectedToMaster()
    {
     SceneManager.LoadScene("SampleScene");
    }

    // Update is called once per frame
    // void Update()
    // {
        
    // }
}
