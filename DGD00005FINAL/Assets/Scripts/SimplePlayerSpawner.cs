using UnityEngine;
using FishNet;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Managing.Scened;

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

    private void OnRemoteConnectionState(NetworkConnection conn, FishNet.Transporting.RemoteConnectionStateArgs args)
    {
        if (playerPrefab == null)
            return;

        if (args.ConnectionState == FishNet.Transporting.RemoteConnectionState.Started)
        {
            NetworkObject nob = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
            InstanceFinder.ServerManager.Spawn(nob, conn);
        }
    }
}