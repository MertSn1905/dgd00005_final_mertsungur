using UnityEngine;
using FishNet;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Connection;
using FishNet.Transporting;

public class CoinCollectorNet : NetworkBehaviour
{
    [Header("Hareket ve Oyun Ayarlari")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private int winScore = 5;
    [SerializeField] private float arenaHalfX = 5.5f;
    [SerializeField] private float arenaHalfY = 3.2f;

    private readonly SyncVar<int> _score = new SyncVar<int>();
    private readonly SyncVar<string> _statusText = new SyncVar<string>("Oyun Hazir");
    private readonly SyncVar<Color> _playerColor = new SyncVar<Color>(Color.white);

    private SpriteRenderer _sr;
    private float _noticeTimer;
    private string _localNotice = "";
    private bool _hostDisconnected;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _playerColor.OnChange += OnPlayerColorChanged;
    }

    private void OnEnable()
    {
        if (InstanceFinder.ClientManager != null)
            InstanceFinder.ClientManager.OnClientConnectionState += OnClientConnState;
    }

    private void OnDisable()
    {
        if (InstanceFinder.ClientManager != null)
            InstanceFinder.ClientManager.OnClientConnectionState -= OnClientConnState;
    }

    private void OnDestroy()
    {
        _playerColor.OnChange -= OnPlayerColorChanged;
    }

    private void OnClientConnState(ClientConnectionStateArgs args)
    {
        if (args.ConnectionState == LocalConnectionState.Stopped && !IsServerInitialized)
        {
            _hostDisconnected = true;
            _localNotice = "HOST CIKTI: Baglanti kesildi, oyun devam edemez.";
            _noticeTimer = 999f;
        }
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        float startX = (OwnerId % 2 == 0) ? -3f : 3f;
        transform.position = new Vector3(startX, 0f, 0f);
        _playerColor.Value = (OwnerId % 2 == 0) ? Color.cyan : Color.yellow;
    }

    private void OnPlayerColorChanged(Color prev, Color next, bool asServer)
    {
        if (_sr != null)
            _sr.color = next;
    }

    private void Update()
    {
        if (!_hostDisconnected && _noticeTimer > 0f)
        {
            _noticeTimer -= Time.deltaTime;
            if (_noticeTimer <= 0f)
                _localNotice = "";
        }

        if (!IsOwner)
            return;

        float h = 0f;
        float v = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v -= 1f;

        Vector3 dir = new Vector3(h, v, 0f).normalized;
        if (dir.sqrMagnitude > 0.001f)
            MoveServerRpc(dir);

        if (Input.GetKeyDown(KeyCode.H))
            RequestFakeScoreCheatServerRpc(10);

        if (Input.GetKeyDown(KeyCode.R))
            RequestHostResetServerRpc(Owner);
    }

    [ServerRpc]
    private void MoveServerRpc(Vector3 dir)
    {
        Vector3 normalizedDir = dir.normalized;
        float clampedX = Mathf.Clamp(transform.position.x + normalizedDir.x * moveSpeed * Time.deltaTime, -arenaHalfX, arenaHalfX);
        float clampedY = Mathf.Clamp(transform.position.y + normalizedDir.y * moveSpeed * Time.deltaTime, -arenaHalfY, arenaHalfY);
        transform.position = new Vector3(clampedX, clampedY, 0f);
    }

    [ServerRpc]
    private void RequestFakeScoreCheatServerRpc(int requestedBonus)
    {
        Debug.LogWarning($"[SERVER] Hile istegi reddedildi! ClientId: {OwnerId}, Istenen bonus: +{requestedBonus}");
        NotifyCheatRejectedTargetRpc(Owner, requestedBonus);
    }

    [TargetRpc]
    private void NotifyCheatRejectedTargetRpc(NetworkConnection conn, int requestedBonus)
    {
        _localNotice = $"HILE REDDEDILDI! Sunucu +{requestedBonus} puan istegini reddetti.";
        _noticeTimer = 4f;
    }

    [ServerRpc]
    private void RequestHostResetServerRpc(NetworkConnection sender)
    {
        // Host baglantisi ClientId 0 olur; guest'ten gelen istek reddedilir
        if (sender.ClientId != 0)
        {
            DenyResetTargetRpc(sender);
            return;
        }

        _score.Value = 0;
        _statusText.Value = "Host tarafindan skor ve Coin sifirlandi.";
        GameObject coinObj = GameObject.Find("Coin");
        if (coinObj != null)
            coinObj.transform.position = Vector3.zero;
    }

    [TargetRpc]
    private void DenyResetTargetRpc(NetworkConnection conn)
    {
        _localNotice = "YETKI YOK: Skor/Coin sifirlama sadece Host'a ozeldir.";
        _noticeTimer = 3.5f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServerInitialized)
            return;

        if (other.gameObject.name == "Coin")
        {
            _score.Value += 1;

            if (_score.Value >= winScore)
            {
                _statusText.Value = $"Kazanan: Oyuncu {OwnerId} ({_score.Value} puan)!";
                _score.Value = 0;
            }
            else
            {
                _statusText.Value = $"Oyuncu {OwnerId} puan aldi! Skor: {_score.Value}";
            }

            float randX = Random.Range(-arenaHalfX, arenaHalfX);
            float randY = Random.Range(-arenaHalfY, arenaHalfY);
            other.transform.position = new Vector3(randX, randY, 0f);
        }
    }

    private void OnGUI()
    {
        if (!IsOwner && !_hostDisconnected)
            return;

        long rtt = InstanceFinder.TimeManager != null ? InstanceFinder.TimeManager.RoundTripTime : 0;

        GUILayout.BeginArea(new Rect(15, 15, 420, 220), GUI.skin.box);
        GUILayout.Label($"Oyuncu ID: {OwnerId} | Skor: {_score.Value}/{winScore}");
        GUILayout.Label($"RTT (Ping): {rtt} ms");
        GUILayout.Label($"Durum: {_statusText.Value}");
        GUILayout.Label("WASD: Hareket | H: Hile Dene | R: Host Sifirla");

        if (!string.IsNullOrEmpty(_localNotice))
            GUILayout.Label(_localNotice);

        GUILayout.EndArea();
    }
}