using UnityEngine;
using FishNet;
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class CoinCollectorNet : NetworkBehaviour
{
    [Header("Hareket ve Oyun Ayarları")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private int winScore = 5;
    [SerializeField] private float arenaHalfX = 6f;
    [SerializeField] private float arenaHalfY = 3.5f;

    // Puan ve durum sunucu tarafından yönetilir, tüm istemcilere senkronize edilir
    private readonly SyncVar<int> _score = new SyncVar<int>();
    private readonly SyncVar<string> _statusText = new SyncVar<string>("Oyun Hazir");

    private Transform _coinTransform;
    private float _cheatMessageTimer;
    private string _localCheatNotice = "";

    public override void OnStartNetwork()
    {
        base.OnStartNetwork();
        GameObject coinObj = GameObject.Find("Circle");
        if (coinObj != null)
            _coinTransform = coinObj.transform;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (IsOwner)
        {
            // İki oyuncunun üst üste doğmaması için farklı tarafta başlat
            float startX = Owner.ClientId == 0 ? -3f : 3f;
            transform.position = new Vector3(startX, 0f, 0f);
        }
    }

    private void Update()
    {
        if (_cheatMessageTimer > 0f)
        {
            _cheatMessageTimer -= Time.deltaTime;
            if (_cheatMessageTimer <= 0f)
                _localCheatNotice = "";
        }

        // Sadece kendi oyuncumuzu kontrol et
        if (!IsOwner)
            return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 dir = new Vector3(h, v, 0f).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;

        // Hile denemesi: H tuşuna basınca sahte +10 puan isteği gönder
        if (Input.GetKeyDown(KeyCode.H))
        {
            RequestFakeScoreCheatServerRpc(10);
        }
    }

    [ServerRpc]
    private void RequestFakeScoreCheatServerRpc(int requestedBonus)
    {
        // Otorite sunucudadır: sahte puan isteğini reddeder
        Debug.LogWarning($"[SERVER] Hile istegi reddedildi! Istenen bonus: +{requestedBonus}");
        NotifyCheatRejectedTargetRpc(Owner, requestedBonus);
    }

    [TargetRpc]
    private void NotifyCheatRejectedTargetRpc(FishNet.Connection.NetworkConnection conn, int requestedBonus)
    {
        _localCheatNotice = $"HILE REDDEDILDI! Sunucu +{requestedBonus} puan istegini geri cevirdi.";
        _cheatMessageTimer = 3f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Puan ve küre ışınlama kararını yalnızca sunucu verir
        if (!IsServerInitialized)
            return;

        if (other.gameObject.name == "Circle")
        {
            _score.Value += 1;

            if (_score.Value >= winScore)
            {
                _statusText.Value = $"Kazanan: Oyuncu {Owner.ClientId} ({_score.Value} puan)!";
                _score.Value = 0;
            }
            else
            {
                _statusText.Value = $"Oyuncu {Owner.ClientId} puan aldi! Skor: {_score.Value}";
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

        GUILayout.BeginArea(new Rect(15, 15, 360, 200), GUI.skin.box);
        GUILayout.Label($"Oyuncu ID: {Owner.ClientId} | Skor: {_score.Value}/{winScore}");
        GUILayout.Label($"RTT (Ping): {rtt} ms");
        GUILayout.Label($"Durum: {_statusText.Value}");
        GUILayout.Label("Kontrol: WASD / Yon Tuslari | H: Hile Dene");

        if (!string.IsNullOrEmpty(_localCheatNotice))
            GUILayout.Label(_localCheatNotice);

        GUILayout.EndArea();
    }
}