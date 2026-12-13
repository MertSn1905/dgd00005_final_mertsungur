using UnityEngine;
using FishNet;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Connection;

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
    private float _cheatMessageTimer;
    private string _localCheatNotice = "";

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _playerColor.OnChange += OnPlayerColorChanged;
    }

    private void OnDestroy()
    {
        _playerColor.OnChange -= OnPlayerColorChanged;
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
        if (_cheatMessageTimer > 0f)
        {
            _cheatMessageTimer -= Time.deltaTime;
            if (_cheatMessageTimer <= 0f)
                _localCheatNotice = "";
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
        {
            MoveServerRpc(dir);
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            RequestFakeScoreCheatServerRpc(10);
        }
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
        _localCheatNotice = $"HILE REDDEDILDI! Sunucu +{requestedBonus} puan istegini reddetti.";
        _cheatMessageTimer = 4f;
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
        if (!IsOwner)
            return;

        long rtt = InstanceFinder.TimeManager != null ? InstanceFinder.TimeManager.RoundTripTime : 0;

        GUILayout.BeginArea(new Rect(15, 15, 380, 210), GUI.skin.box);
        GUILayout.Label($"Oyuncu ID: {OwnerId} | Skor: {_score.Value}/{winScore}");
        GUILayout.Label($"RTT (Ping): {rtt} ms");
        GUILayout.Label($"Durum: {_statusText.Value}");
        GUILayout.Label("Hareket: WASD / Yon Tuslari | H: Hile Dene");

        if (!string.IsNullOrEmpty(_localCheatNotice))
            GUILayout.Label(_localCheatNotice);

        GUILayout.EndArea();
    }
}