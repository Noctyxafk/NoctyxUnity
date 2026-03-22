using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;
using Photon.Realtime;
using ExitGames.Client.Photon;

public class PlayerSetting : MonoBehaviourPunCallbacks
{
    [SerializeField] private int health;
    [SerializeField] private int maxHealth;
    [SerializeField] private Slider healthBar;
    private PhotonView _pv;
    private GameNetworkManager gameManager;
    private const byte GAME_IS_WIN = 0;
    private int protection;

    private void Awake()
    {
        _pv = GetComponent<PhotonView>();
        gameManager = gameObject.GetComponentInParent<GameNetworkManager>();
    }

    private void Start()
    {
        health = maxHealth;
     //   healthBar.value = health;
    }
    private void Update()
    {
      //  healthBar.value = health;
        Debug.Log(health);
    }

    public void TakeDamage(int value)
    {
        _pv.RPC(nameof(UpdateHealth), RpcTarget.All, value);
    }

    [PunRPC]
    public void UpdateHealth(int value)
    {
        value -= protection;
        if (value < 0)
            return;
        health -= value;
        Debug.Log("minus health");
        if (health <= 0)
        {
            if (!_pv.IsMine) return;
            SendWinEvent();
            gameManager.OnGameOver.Invoke();
        }
        healthBar.value = health;

    }

    public override void OnEnable()
    {
        PhotonNetwork.NetworkingClient.EventReceived += OnNetworkEventCome;
    }
    public override void OnDisable()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= OnNetworkEventCome;
    }

    private void OnNetworkEventCome(EventData obj)
    {
        if(obj.Code == GAME_IS_WIN)
        {
            if (!_pv.IsMine) return;
            gameManager.OnGameWin.Invoke();
        }
    }
    private void SendWinEvent()
    {
        object[] datas = null;

        PhotonNetwork.RaiseEvent(GAME_IS_WIN, datas, RaiseEventOptions.Default, SendOptions.SendUnreliable);
    }

}
