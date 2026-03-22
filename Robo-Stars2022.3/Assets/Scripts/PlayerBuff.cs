using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class PlayerBuff : MonoBehaviour
{
    [SerializeField] protected int addHealth;
    protected int currentCountAddHealth;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
public int GetCurrentCountAddHealth()
{
    return currentCountAddHealth;
}
protected void LoadBuffs()
{
    currentCountAddHealth = PlayerPrefs.GetInt("CurrentCountAddHealth");
}
protected void SaveBuffs()
{
    PlayerPrefs.SetInt("CurrentCountAddHealth", currentCountAddHealth);
}
public void BuyBuff()
{
    PlayerStatisticComponent playerStatisticComponent = GetComponent<PlayerStatisticComponent>();
    if(playerStatisticComponent.GetCountBuffPoints() > 0)
    {
        playerStatisticComponent.TakeCountBuffPoints();
        currentCountAddHealth += addHealth;
        SaveBuffs();
    }
}

}
