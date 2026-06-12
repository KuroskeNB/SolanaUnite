using Solana.Unity.Wallet;
using UnityEngine;

public class WalletManager : MonoBehaviour
{
    public static WalletManager Instance; // Синглтон для доступа из других классов
    public Account Account; // Текущий аккаунт, переживает смену сцен благодаря DontDestroyOnLoad
    public double balance;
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
    }
}