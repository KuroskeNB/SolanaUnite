using Solana.Unity.Programs;
using Solana.Unity.Programs.Models;
using Solana.Unity.Extensions;
using Solana.Unity.Rpc;
using Solana.Unity.Rpc.Builders;
using Solana.Unity.Wallet;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using System.Collections.Generic;
using Solana.Unity.SDK;
using System;
using Solana.Unity.Rpc.Models;
using Photon.Pun;

public class SolanaTransfer : MonoBehaviour
{
    private static readonly IRpcClient rpcClient=ClientFactory.GetClient(Cluster.DevNet);

    public async void TransferSolWithSign(Account senderAccount, string recipientPublicKey, ulong lamports,TMP_Text notify)
    {
        try
    {
       //senderAccount = WalletManager.Instance.Account;
        
        if (senderAccount == null)
        {
            notify.text = "Кошелек не подключен!";
            return;
        }

        //recipientPublicKey = "GsLmhen2DVetwVyKEi2CHQkUQyUUrAhb3za5B6Y11BCe";
        lamports = 25000000;

        // Получаем последний хэш блока
        var blockHash = await rpcClient.GetLatestBlockHashAsync();
        
        // Создаем builder транзакции
         var transaction = new TransactionBuilder()
            .SetRecentBlockHash(blockHash.Result.Value.Blockhash)
            .SetFeePayer(senderAccount)
            .AddInstruction(SystemProgram.Transfer(
                senderAccount.PublicKey,
                new PublicKey(recipientPublicKey),
                lamports
            ))
            .AddInstruction(MemoProgram.NewMemoV2("Manual sign test"))
            .Build(new List<Account> { senderAccount }); // Передаем аккаунт для подписи

        // Проверяем, инициализирован ли WalletBase
        if (Web3.Instance.WalletBase == null)
        {
            notify.text = "Ошибка: WalletBase не инициализирован!";
            return;
        }
        var signedTransaction = await Web3.Instance.WalletBase.SignTransaction(Transaction.Deserialize(transaction));
    
    notify.text += "Sending transaction ";
        // Отправка транзакции
        var transactionResult = await rpcClient.SendTransactionAsync(signedTransaction.Serialize());

        if (transactionResult.WasSuccessful)
        {
            notify.text = $"Success! Signature: {transactionResult.Result}";
        }
        else
        {
            notify.text = $"Error transaction: {transactionResult.Reason}";
        }
    }
    catch (Exception e)
    {
        notify.text = $"Error: {e.Message}";
        if(e.Message.Contains("Unable to parse"))
        TransferSolWithSign(senderAccount,recipientPublicKey,lamports,notify);
    }
    }

    public async void TransferSolDirect(Account senderAccount, string recipientPublicKey, ulong lamports, PhotonView receiverView)
    {
        try
    {
       //senderAccount = WalletManager.Instance.Account;
        
        if (senderAccount == null)
        {
            receiverView.RPC("GameNotify",receiverView.Owner,"Кошелек не подключен!");
            return;
        }
        if (string.IsNullOrEmpty(recipientPublicKey))
        {
            receiverView.RPC("GameNotify",receiverView.Owner,"Ошибка: RecipientPublicKey пустой!");
            return;
        }
        receiverView.RPC("GameNotify",receiverView.Owner,$"RecipientPublicKey {recipientPublicKey}");
        if (lamports==0)
        {
            receiverView.RPC("GameNotify",receiverView.Owner,"Ошибка: lamports пустой!");
            return;
        }


        //recipientPublicKey = "GsLmhen2DVetwVyKEi2CHQkUQyUUrAhb3za5B6Y11BCe";
        lamports = 2500000;

        // Получаем последний хэш блока
        var blockHash = await rpcClient.GetLatestBlockHashAsync();
        
        // Создаем builder транзакции
         var transaction = new TransactionBuilder()
            .SetRecentBlockHash(blockHash.Result.Value.Blockhash)
            .SetFeePayer(senderAccount)
            .AddInstruction(SystemProgram.Transfer(
                senderAccount.PublicKey,
                new PublicKey(recipientPublicKey),
                lamports
            ))
            .AddInstruction(MemoProgram.NewMemoV2("Manual sign test"))
            .Build(senderAccount); // Передаем аккаунт для подписи
        // Отправка транзакции
        var transactionResult = await rpcClient.SendTransactionAsync(transaction);

        if (transactionResult.WasSuccessful)
        {
            receiverView.RPC("GameNotify",receiverView.Owner,$"Success! Signature: {transactionResult.Result}");
        }
        else
        {
            receiverView.RPC("GameNotify",receiverView.Owner,$"Error transaction: {transactionResult.Reason}recipientPublicKey{recipientPublicKey}senderAccount{senderAccount.PublicKey}");
        }
    }
    catch (Exception e)
    {
        receiverView.RPC("GameNotify",receiverView.Owner,$" Error: {e.Message}recipientPublicKey{recipientPublicKey}");
        if(e.Message.Contains("Unable to parse"))
        TransferSolDirect(senderAccount,recipientPublicKey,lamports,receiverView);
    }
    }
    
}