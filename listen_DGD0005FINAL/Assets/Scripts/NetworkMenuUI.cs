using UnityEngine;
using FishNet;

public class NetworkMenuUI : MonoBehaviour
{
    private string _ipAddress = "127.0.0.1";
    private string _portText = "7770";

    private void OnGUI()
    {
        if (InstanceFinder.IsServerStarted || InstanceFinder.IsClientStarted)
            return;

        GUILayout.BeginArea(new Rect(15, 15, 300, 200), GUI.skin.box);
        GUILayout.Label("Listen Server - Host IP Adresi:");
        _ipAddress = GUILayout.TextField(_ipAddress);

        GUILayout.Label("Port:");
        _portText = GUILayout.TextField(_portText);

        GUILayout.Space(8);

        if (GUILayout.Button("Start Host (Part B)"))
        {
            ApplyTransportSettings();
            InstanceFinder.ServerManager.StartConnection();
            InstanceFinder.ClientManager.StartConnection();
        }

        if (GUILayout.Button("Start Guest (Client)"))
        {
            ApplyTransportSettings();
            InstanceFinder.ClientManager.StartConnection();
        }

        GUILayout.EndArea();
    }

    private void ApplyTransportSettings()
    {
        var transport = InstanceFinder.TransportManager.Transport;
        if (transport == null)
            return;

        transport.SetClientAddress(_ipAddress);
        if (ushort.TryParse(_portText, out ushort port))
            transport.SetPort(port);
    }
}