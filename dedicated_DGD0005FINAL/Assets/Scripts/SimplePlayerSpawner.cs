using UnityEngine;
using FishNet;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Transporting;

public class SimplePlayerSpawner : MonoBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;

    private void OnEnable()
    {
        if (InstanceFinder.ServerManager != null)
            InstanceFinder.ServerManager.OnRemoteConnectionState += OnRemoteConnectionState;
    }

    private void OnDisable()
    {
        if (InstanceFinder.ServerManager != null)
            InstanceFinder.ServerManager.OnRemoteConnectionState -= OnRemoteConnectionState;
    }

    private void OnRemoteConnectionState(NetworkConnection conn, RemoteConnectionStateArgs args)
    {
        if (playerPrefab == null || conn == null)
            return;

        if (args.ConnectionState == RemoteConnectionState.Started)
        {
            float spawnX = conn.ClientId % 2 == 0 ? -3f : 3f;
            NetworkObject nob = Instantiate(playerPrefab, new Vector3(spawnX, 0f, 0f), Quaternion.identity);
            InstanceFinder.ServerManager.Spawn(nob, conn);
        }
    }
}