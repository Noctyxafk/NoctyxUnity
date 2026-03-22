using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Photon.Pun;


public class GameNetworkManager : MonoBehaviour
{
    public UnityEvent OnGameOver;
    public UnityEvent OnGameWin;
    [SerializeField] private GameObject allPlayerUI;
    private PhotonView pv;
    // Start is called before the first frame update
    private void Awake()
    {
        pv = gameObject.GetPhotonView();
    }
    void Start()
    {
        if(!pv.IsMine)
        {
            allPlayerUI.SetActive(false);
            return;
        }
    }
    public void OutOfBattleButton()
    {
        PhotonNetwork.AutomaticallySyncScene = false;
        PhotonNetwork.Disconnect();
        SceneManager.LoadScene(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
