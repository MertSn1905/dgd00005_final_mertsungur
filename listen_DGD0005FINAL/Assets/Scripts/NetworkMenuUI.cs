using UnityEngine;
using FishNet;

public class NetworkMenuUI : MonoBehaviour
{
    private string _ipAddress = "127.0.0.1";
    private string _portText = "7770";

    private void OnGUI()
    {
        // Zaten bağlantı kurulduysa menüyü gizle
        if (InstanceFinder.IsServerStarted || InstanceFinder.IsClientStarted)
            return;

        GUILayout.BeginArea(new Rect(15, 15, 260, 210), GUI.skin.box);
        GUILayout.Label("Sunucu IP Adresi:");
        _ipAddress = GUILayout.TextField(_ipAddress);

        GUILayout.Label("Port:");
        _portText = GUILayout.TextField(_portText);

        GUILayout.Space(8);

        if (GUILayout.Button("Start Dedicated Server (Part A)"))
        {
            ApplyTransportSettings();
            InstanceFinder.ServerManager.StartConnection();
        }

        if (GUILayout.Button("Start Client (Oyuncu Katil)"))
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