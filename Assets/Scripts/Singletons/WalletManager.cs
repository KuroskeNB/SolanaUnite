using Solana.Unity.Wallet;
using Solana.Unity.Wallet.Utilities;
using UnityEngine;

public class WalletManager : MonoBehaviour
{
    public static WalletManager Instance; // Синглтон для доступа из других классов
    public Account Account; // Текущий аккаунт
    public double balance;
    public string PrivateKey; // Приватный ключ в виде строки
    private void Awake()
    {
        // Создаем Singleton для сохранения объекта
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Сохраняем объект при смене сцен
        }
        else
        {
            Destroy(gameObject); // Удаляем дублирующий объект
        }
    }
    public void SetAccount(Account account)
    {
        Account = account;
        PrivateKey = account.PrivateKey.Key;
    }
    public void LoadAccount()
    {
        if (!string.IsNullOrEmpty(PrivateKey))
        {
            Account.PrivateKey.Key = PrivateKey; // Восстанавливаем аккаунт из приватного ключа
        }
    }
}