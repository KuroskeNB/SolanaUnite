using Solana.Unity.Programs;
using Solana.Unity.Rpc;
using Solana.Unity.Rpc.Builders;
using Solana.Unity.Wallet;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using Solana.Unity.SDK;
using System;
using System.Threading.Tasks;
using Solana.Unity.Rpc.Models;
using Photon.Pun;

public class SolanaTransfer : MonoBehaviour
{
    private static readonly IRpcClient rpcClient=ClientFactory.GetClient(Cluster.DevNet);
    private const int MaxRetries = 3; // Ограничиваем повторы вместо бесконечной рекурсии

    public async Task TransferSolWithSign(Account senderAccount, string recipientPublicKey, ulong lamports, TMP_Text notify)
    {
        if (senderAccount == null)
        {
            notify.text = "Кошелек не подключен!";
            return;
        }
        if (string.IsNullOrEmpty(recipientPublicKey) || lamports == 0)
        {
            notify.text = "Ошибка: не задан получатель или сумма!";
            return;
        }

        for (int attempt = 1; attempt <= MaxRetries; attempt++)
        {
            try
            {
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
                    .AddInstruction(MemoProgram.NewMemoV2("Bet deposit"))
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
                return;
            }
            catch (Exception e)
            {
                notify.text = $"Error: {e.Message}";
                // Повторяем только при ошибке парсинга blockhash, остальные ошибки — окончательные
                if (!e.Message.Contains("Unable to parse")) return;
            }
        }
    }

    public async Task TransferSolDirect(Account senderAccount, string recipientPublicKey, ulong lamports, PhotonView receiverView)
    {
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
        if (lamports==0)
        {
            receiverView.RPC("GameNotify",receiverView.Owner,"Ошибка: lamports пустой!");
            return;
        }

        for (int attempt = 1; attempt <= MaxRetries; attempt++)
        {
            try
            {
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
                    .AddInstruction(MemoProgram.NewMemoV2("Winner payout"))
                    .Build(senderAccount); // Передаем аккаунт для подписи

                // Отправка транзакции
                var transactionResult = await rpcClient.SendTransactionAsync(transaction);

                if (transactionResult.WasSuccessful)
                {
                    receiverView.RPC("GameNotify",receiverView.Owner,$"Success! Signature: {transactionResult.Result}");
                }
                else
                {
                    receiverView.RPC("GameNotify",receiverView.Owner,$"Error transaction: {transactionResult.Reason}");
                }
                return;
            }
            catch (Exception e)
            {
                receiverView.RPC("GameNotify",receiverView.Owner,$"Error: {e.Message}");
                // Повторяем только при ошибке парсинга blockhash, остальные ошибки — окончательные
                if (!e.Message.Contains("Unable to parse")) return;
            }
        }
    }

}
