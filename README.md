# CoinCollector — FishNet 2D Multiplayer Networked Game

This repository contains two versions of a two-player 2D coin-collecting game built using **Dedicated Server** (`dedicated/`) and **Listen Server** (`listen/`) architectures.

## Environment and Version Information
* **Unity Editor:** `6000.3.2f1`
* **Networking Package:** FishNet (`4.7.4R` / `4.7.5R`)
* **Platform:** Windows (2D single-scene arena, `Coin` object, and player objects)

## Repository Structure
* `dedicated/` — Part A: Unity project configured for Windows Dedicated Server and Client architecture.
* `listen/` — Part B: Unity project configured for Host and Guest (Client) workflow without a separate server build.
* `README.md` — Project setup, execution instructions, controls, and testing details.

## Shared Gameplay Mechanics and Controls
* **Movement:** `WASD` or `Arrow Keys` (processed on the server via `MoveServerRpc` and clamped within arena boundaries).
* **Scoring and Winning:** When a player collides with the `Coin` object (`OnTriggerEnter2D` runs on the server), their score increments, the winner status updates upon reaching the target score, and the `Coin` respawns at a new random position.
* **Player Color and Spawn Position:** Based on `OwnerId`, players spawn at opposite starting positions with distinct colors (`Color.cyan` / `Color.yellow`).
* **Cheat Rejection (`H` Key):** Pressing `H` sends a fake score request to the server via `RequestFakeScoreCheatServerRpc`; the server rejects the request and notifies the client via `TargetRpc`.
* **RTT (Ping) Display:** Displays `InstanceFinder.TimeManager.RoundTripTime` in milliseconds (`ms`) on screen via `OnGUI`.

---

## Part A: Dedicated Server (`dedicated/`) How to Run
1. **Start the Server Build:** Launch the Windows Dedicated Server build so it begins listening for connections.
2. **Start the Client Builds:** Launch two client builds (or clients on two separate devices) and connect to the server's IP address and port.
3. **Test Scenarios:**
   * Simultaneous movement of both players, distinct color/spawn assignments, and coin collection synchronization.
   * Pressing `H` to verify server-side rejection of fake score requests.
   * Monitoring RTT (`ms`) values on screen.

---

## Part B: Listen Server (`listen/`) How to Run
1. **Start Host:** Run the `listen` build on the first device, configure the IP and port in `NetworkMenuUI`, and click **Start Host** (starts as both server and client simultaneously).
2. **Connect Guest (Client):** Run the `listen` build on the second device, enter the Host's IP address and port, and click **Start Guest (Client)**.
3. **Host-Only Privilege (`R` Key):** Pressing `R` triggers a server-side `sender.ClientId` check; only the Host (`ClientId == 0`) can reset the score and `Coin` position, while requests from a Guest are denied with an on-screen warning.
4. **Host Disconnection Handling:** When the Host closes the connection, the Guest detects the disconnect via `OnClientConnectionState` and displays an on-screen notification message.

---

## Network Latency (150 ms RTT) Testing and Videos
* **Latency Simulation:** Approximately `150 ms` RTT (ping) latency was simulated during two-device testing to observe movement, coin synchronization, cheat rejection, and host privilege/disconnection behavior.
* **Recorded Videos:**
  * Part A (Dedicated Server) Dual-Screen Recording: `[Video Link]`
  * Part B (Listen Server) Dual-Screen Recording: `[Video Link]`
  * Short Overview Video: `[Video Link]`

## Student and AI Usage Information
* **Author:** `[Full Name]` — `[Student ID]`
* **AI Tools Used:** Gemini was used for assistance with scripting, debugging (`CS1022` and similar compilation errors), configuration, and documentation.
