using UnityEngine;
using Solana.Unity.Wallet;
using Solana.Unity.SDK;
using Solana.Unity.Rpc;
using UnityEngine.UI;

public class SolanaIntegrator : MonoBehaviour
{
     //Apublic static SolanaIntegrator Instance;
     public InputField privateKeyInput;
    public Text loggedText;
    //private Account WalletAccount;
    public Text balanceText;
    private void OnEnable()
    {
     Web3.OnLogin += OnLogin;
     Web3.OnBalanceChange += OnBalanceChange;   
    }
    public void LogInWallet()
    {
      Wallet newWallet = new Wallet(privateKeyInput.text);
      if(newWallet.GetAccount(0)!=null)
      {
      WalletManager.Instance.SetAccount(newWallet.GetAccount(0));
      if(loggedText)
    loggedText.text=WalletManager.Instance.Account.PrivateKey.ToString();
      }
    }
    private void OnDisable()
    {
    Web3.OnBalanceChange -= OnBalanceChange;
    Web3.OnLogin -= OnLogin;
    }

    private void OnLogin(Account account)
    {
      if (account.PrivateKey == null || account.PrivateKey.Key == null)
    {
        loggedText.text="LoginWithAdapter: No private key available! Transactions might fail.";
    }
    else{
      if (loggedText)
        loggedText.text = account.PrivateKey.ToString();
    }
    
    WalletManager.Instance.SetAccount(account);
    }

    private void OnBalanceChange(double solBalance)
    {
      WalletManager.Instance.balance=solBalance;
        if(balanceText)
        balanceText.text=solBalance.ToString();
    }
   void Start()
    {
         // Пример использования синглтона
        Debug.Log("SolanaIntegrator запущен!");
        if(WalletManager.Instance.Account!=null)
        {
          if(balanceText)
        balanceText.text=WalletManager.Instance.balance.ToString();
        }
    }

}
