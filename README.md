# CoinCollector — FishNet 2D Multiplayer Networked Game

This repository contains two implementations of a two-player 2D coin-collecting game built using **Dedicated Server** (`dedicated/`) and **Listen Server** (`listen/`) architectures.

## Environment and Version Information
* **Unity Editor:** `6000.3.2f1`
* **Networking Package:** FishNet (`4.7.4R` / `4.7.5R`)
* **Platform:** Windows (2D single-scene arena, `Coin` object, and two player objects)

## Repository Structure
* `dedicated/` — **Part A:** Unity project configured for a standalone Windows Dedicated Server and two Client builds.
* `listen/` — **Part B:** Unity project configured for a Host and Guest (Client) workflow without a separate server build.
* `README.md` — Setup, step-by-step execution instructions, controls, latency observations, and video links.

## Shared Gameplay Mechanics and Controls
* **Movement (`WASD` / `Arrow Keys`):** Client inputs are sent to the server via `MoveServerRpc` and clamped within arena boundaries on the server.
* **Scoring and Winning:** When a player collides with the `Coin` object (`OnTriggerEnter2D` runs on the server), their score increments, the winner status updates upon reaching the target score, and the `Coin` respawns at a new random position.
* **Player Color and Spawn Position:** Based on `OwnerId`, players spawn at opposite starting positions with distinct colors (`Color.cyan` / `Color.yellow`).
* **Cheat Rejection (`H` Key):** Pressing `H` sends a fake score request via `RequestFakeScoreCheatServerRpc`. The server rejects the unauthorized request and notifies the client with an on-screen warning via `TargetRpc`.
* **RTT (Ping) Display:** Displays `InstanceFinder.TimeManager.RoundTripTime` in milliseconds (`ms`) on screen via `OnGUI`.

---

## Part A: Dedicated Server (`dedicated/`) — Step-by-Step Guide
1. **Start the Dedicated Server:** Launch the Windows Dedicated Server executable (`DedicatedServer`) so it starts listening on port `7770`.
2. **Find the Server IP Address:** On the server machine, open Command Prompt (`cmd`), run `ipconfig`, and note the local **IPv4 Address** (e.g., `192.168.1.x`).
3. **Connect Two Clients:** Launch the client build (`DedicatedClient`) on two separate computers on the same network, enter the server's IPv4 address and port (`7770`), and connect both players.
4. **Verify Gameplay and Security:**
   * Move both players simultaneously with `WASD` / Arrow Keys and collect coins to verify server-authoritative scoring and coin respawning.
   * Press `H` on a client to confirm the server blocks the fake bonus score request and displays a rejection warning.

---

## Part B: Listen Server (`listen/`) — Step-by-Step Guide
1. **Start the Host:** Run the `listen` build on the first computer, set the IP and port (`7770`) in `NetworkMenuUI`, and click **Start Host** (runs as both server and player).
2. **Connect the Guest (Client):** Run the `listen` build on the second computer, enter the Host's local IPv4 address and port (`7770`), and click **Start Guest (Client)**.
3. **Verify Host-Only Privilege (`R` Key):**
   * Press `R` on the **Guest** computer: the server checks `OwnerId` and denies the reset request with an on-screen permission warning.
   * Press `R` on the **Host** computer: the server resets the score to `0` and moves the `Coin` back to the center `(0, 0, 0)`.
4. **Verify Host Disconnection:** Close the game on the Host computer; the Guest detects the connection state change (`OnClientConnectionState`) and displays a host disconnection notice on screen.

---

## Network Latency (~150 ms RTT) Testing and Videos
* **Latency Simulation:** Using Clumsy on UDP port `7770` (`~75 ms` inbound and `~75 ms` outbound delay), total RTT was tested around `160–180 ms` across two computers. Under this latency, movement shows noticeable RPC input delay while server-authoritative coin collection, cheat rejection, and host privileges remain synchronized. In Listen Server mode, the Host experiences zero local delay while the Guest experiences the simulated RTT lag.
* **Recorded Videos:**
  * **Part A (Dedicated Server):** https://drive.google.com/file/d/150nPXiHVy1iZWiAPh3aAUahxdJ9T6PON/view?usp=sharing
  * **Part B (Listen Server):** https://drive.google.com/file/d/1FJJbAwNI_B6QdT9cuzUPrBeZxPhqytKn/view?usp=sharing
  * **Showcase Trailer (~1 min):** https://drive.google.com/file/d/1zpkU5IvfU_iJWENoe62zLk4vDn5WYaqi/view?usp=drive_link

## Author and AI Usage Disclosure
* **Student:** Mert Sungur — `2500004178`
* **Repository:** https://github.com/MertSn1905/dgd00005_final_mertsungur
* **AI Tools Used:** Gemini was used for assistance with script debugging, English phrasing/translation for video narration, and documentation formatting.