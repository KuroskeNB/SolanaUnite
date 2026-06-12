# SolanaUnite

A multiplayer first-person shooter prototype built with Unity, where two players wager SOL on the outcome of a match. Bets are held in an escrow account during the game, and the winner of the required number of rounds receives the pot (minus a 5% fee).

> ⚠️ **Prototype.** Runs on Solana **devnet** only. The escrow is held by the master client (a player), not by an on-chain program or dedicated server — do not use with real funds.

## Tech stack

| Component | Purpose |
|---|---|
| [Unity 2022.3](https://unity.com/) | Game engine |
| [Photon PUN 2](https://www.photonengine.com/pun) | Multiplayer networking, rooms and lobby |
| [Solana Unity SDK](https://github.com/magicblock-labs/Solana.Unity-SDK) | Wallet connection, transactions, RPC |
| [UniTask](https://github.com/Cysharp/UniTask) | Async utilities |

## How it works

1. **Connect a wallet** — log in via the Solana Unity SDK (`SolanaIntegrator` / `WalletManager`). Only the public key is ever displayed or sent over the network.
2. **Create or join a room** — rooms carry a bet amount and a rounds-to-win target as Photon room properties (`MenuManager`, `LobbyListManager`).
3. **Place a bet** — the master client generates a fresh escrow account and shares **only its public key** with the room. Each player transfers the bet to the escrow address (`SolanaTransfer.TransferSolWithSign`).
4. **Fight** — first-person shooting; hitting an opponent wins the round. Round wins are tallied by the master client (`GameManager`).
5. **Payout** — when a player reaches the rounds-to-win target, the master client pays the pot minus 5% from the escrow to the winner's wallet (`SolanaTransfer.TransferSolDirect`).

## Controls

| Key | Action |
|---|---|
| `WASD` + mouse | Move / look |
| `Space` | Jump |
| `LMB` | Shoot |
| `Y` | Register wallet and send bet to escrow |
| `G` | Claim round win (debug) |
| `T` | Leave room |

## Getting started

1. Clone the repository and open the project in **Unity 2022.3.x**.
2. Set your Photon App ID in `Assets/Photon/PhotonUnityNetworking/Resources/PhotonServerSettings.asset` (Window → Photon Unity Networking → Highlight Server Settings).
3. Open the entry scene and press Play. Use a devnet wallet with airdropped SOL ([faucet](https://faucet.solana.com/)).
4. For a multiplayer test, run a second instance (build, or ParrelSync) and join the same room.

## Project structure

```
Assets/Scripts/
├── ConnectToServer.cs        # Photon connection bootstrap
├── MenuManager.cs            # Room creation/joining with bet properties
├── LobbyListManager.cs       # Lobby room list UI
├── PlayerSpawner.cs          # Spawns the local player into the room
├── Player.cs                 # Movement, shooting, betting input
├── PlayerUI.cs               # Score, bet info and notifications
├── GameManager.cs            # Round tally, escrow account, winner payout
├── SolanaTransfer.cs         # SOL transfer transactions (devnet)
└── Singletons/
    ├── WalletManager.cs      # Persistent wallet account holder
    └── SolanaIntegrator.cs   # Wallet login and balance UI
```

## Known limitations

- The master client is also a player and is trusted to tally wins and hold the escrow key. A trustless version would move escrow and arbitration into an on-chain program (e.g. Anchor) or a dedicated server.
- Devnet only; transfer amounts are denominated in lamports from the room's `bet` property.
- Supports exactly two players per match.
