using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using TMPro;
using Solana.Unity.Soar.Accounts;
using UnityEngine.SceneManagement;
using Solana.Unity.Wallet;
using System.Threading.Tasks;
using System;

public class Player : MonoBehaviourPunCallbacks
{
     [SerializeField] private Camera playerCamera; // Камера игрока
    [SerializeField] private float shootingDistance = 100f; // Дистанция стрельбы
    public TMP_Text AddressText;
    public PlayerUI playerUI;
    public float moveSpeed = 5f; // Скорость передвижения
    public float jumpForce = 5f; // Сила прыжка
    public float mouseSensitivity = 2f; // Чувствительность мыши
    public Transform cameraTransform; // Ссылка на камеру, прикрепленную к игроку
    private int bet;
    private Rigidbody rb; // Rigidbody для физики
    private PhotonView view;
    private float verticalLookRotation = 0f; // Угол поворота камеры по вертикали
    private bool isGrounded = true; // Проверка, стоит ли игрок на земле
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        view = GetComponent<PhotonView>();
        if(WalletManager.Instance)
        WalletManager.Instance.LoadAccount();
        if (cameraTransform == null)
        {
            Debug.LogError("Камера не прикреплена к игроку. Укажите Transform камеры в инспекторе.");
        }
        bet=(int)PhotonNetwork.CurrentRoom.CustomProperties["bet"];
        if (view.IsMine)
    {
        cameraTransform.gameObject.SetActive(true); // Включить камеру только для локального игрока
    }
    else
    {
        cameraTransform.gameObject.SetActive(false); // Отключить камеру для удалённых игроков
    }
        Cursor.lockState = CursorLockMode.Locked; // Заблокировать курсор в центре экрана
        if (WalletManager.Instance==null || WalletManager.Instance.Account == null)
        {
            AddressText.text="Аккаунт не найден! Убедитесь, что кошелек подключен.";
        }
        else
        {
            // Отображаем публичный ключ (адрес кошелька)
            AddressText.text = WalletManager.Instance.Account.PublicKey.ToString();
        }

        if (photonView.IsMine)
{
    // Только для текущего игрока (если это MasterClient или локальный клиент)
    }
    }
    private void Actions()
    {
     if (Input.GetMouseButtonDown(0)) // Проверка нажатия левой кнопки мыши
        {
            Shoot();
        }
        // Управление движением
        float moveX = Input.GetAxis("Horizontal"); // Влево-вправо (A/D)
        float moveZ = Input.GetAxis("Vertical"); // Вперед-назад (W/S)

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        rb.velocity = new Vector3(move.x * moveSpeed, rb.velocity.y, move.z * moveSpeed);

        // Прыжок
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
        if(Input.GetKeyDown(KeyCode.T))
        {
            ExitRoom();
        }
        // Вращение игрока вправо-влево
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.Rotate(0, mouseX, 0);

        // Вращение камеры вверх-вниз
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        verticalLookRotation -= mouseY;
        verticalLookRotation = Mathf.Clamp(verticalLookRotation, -90f, 90f); // Ограничение угла обзора
        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(verticalLookRotation, 0, 0);
        }
    }
    void Transactions()
    {
        if(Input.GetKeyDown(KeyCode.J)&&!PhotonNetwork.IsMasterClient)
        {
            GetComponent<PlayerUI>().Notify("tries to RegisterPlayerAccount");
            GameManager.Instance.photonView.RPC("RegisterPlayerAccount",  RpcTarget.MasterClient, photonView.ViewID, "no key");
            GetComponent<PlayerUI>().Notify("after RegisterPlayerAccount");
        }
        if(WalletManager.Instance.Account==null || !view.IsMine) return;
      if(Input.GetKeyDown(KeyCode.Y))
        {
            try
            {
             GetComponent<PlayerUI>().Notify("tries to register account");
             GameManager.Instance.photonView.RPC("RegisterPlayerAccount", RpcTarget.MasterClient, photonView.ViewID, WalletManager.Instance.Account.PublicKey.ToString());
             GetComponent<PlayerUI>().Notify("after to register account");
            }
            catch (Exception e)
            {
             GetComponent<PlayerUI>().Notify(e.Message);
            }

            //transfer sol to game ccount
            SolanaTransfer transfer = FindObjectOfType<SolanaTransfer>();
            if(PhotonNetwork.IsMasterClient)// master client
            {
            if(transfer&&GameManager.Instance.gameAccount!=null)
            {
            transfer.TransferSolWithSign(WalletManager.Instance.Account, GameManager.Instance.gameAccount.PublicKey,(ulong)bet,AddressText);
            GetComponent<PlayerUI>().Notify("tries to transfer with sign");
            }
            }
            else // client
            {
             GameManager.Instance.photonView.RPC("RequestManagerAccount",RpcTarget.MasterClient);
             if(transfer&&GameManager.Instance.gameAccount!=null)
             transfer.TransferSolWithSign(WalletManager.Instance.Account, GameManager.Instance.gameAccount.PublicKey,(ulong)bet,AddressText);
             //GetComponent<PlayerUI>().Notify("tries to transfer with sign"); 
            }

            if(GetComponent<PlayerUI>())
            GetComponent<PlayerUI>().startPanel.SetActive(false);
        }
        if(Input.GetKeyDown(KeyCode.R))
        {
            GameManager.Instance.RewardWinner(gameObject);
        }
    }

    void Update()
    {
        if(view.IsMine)
        {
            Actions();
            Transactions();
            if(Input.GetKeyDown(KeyCode.G))
            {
                if(GameManager.Instance)
                    {
                        GameManager.Instance.RestartGame(view.ViewID);
                    }
            }
        }
    }

    Account GetPlayerAccount()
    {
        return WalletManager.Instance.Account;
    }

    private void ExitRoom()
    {
     PhotonNetwork.LeaveRoom();
     SceneManager.LoadScene("SampleScene");
    }

    private void Shoot()
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, shootingDistance))
        {
            if(playerUI)
            // Проверяем, попали ли мы в игрока
            if (hit.collider.CompareTag("Player"))
            {
                PhotonView targetPhotonView = hit.collider.GetComponent<PhotonView>();
                if (targetPhotonView != null && !targetPhotonView.IsMine) // Убеждаемся, что это чужой игрок
                {
                    targetPhotonView.RPC("TakeDamage", targetPhotonView.Owner, 10); // Передаём урон через RPC
                    if(GameManager.Instance)
                    {
                        GameManager.Instance.RestartGame(view.ViewID);//photonView.RPC("RestartGame",RpcTarget.MasterClient,view.ViewID);
                    }
                    if(playerUI)
                    playerUI.Notify("You hit player");
                }
            }
        }
    }

    [PunRPC]
    public void TakeDamage(int damage, PhotonMessageInfo info)
    {
        Debug.Log($"{info.Sender.NickName} нанес {damage} урона!");
        // Логика обработки урона (например, уменьшение здоровья)
        if (photonView.IsMine) // Проверка, что это локальный игрок
    {
        // Получаем PlayerUI текущего игрока
        PlayerUI localPlayerUI = GetComponent<PlayerUI>();
        if (localPlayerUI != null)
        {
            localPlayerUI.Notify("You were damaged");
        }
    }
    else
    {
        // Отправляем RPC на UI удаленного игрока
        photonView.RPC("NotifyRemote", photonView.Owner, "You were damaged");
    }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Проверяем, стоит ли игрок на земле
        if (collision.contacts[0].point.y < transform.position.y - 0.5f)
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        // Игрок в воздухе
        isGrounded = false;
    }
}
