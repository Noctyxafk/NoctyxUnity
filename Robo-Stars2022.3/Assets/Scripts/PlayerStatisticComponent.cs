using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatisticComponent : MonoBehaviour
{
    protected int playerLevel;
    protected int currentEXP;
    protected int EXPtoNextLevel;
    protected const int START_EXP_VALUE = 500;
    protected int countBuffPoints;

    public virtual void Awake()
    {
        playerLevel = PlayerPrefs.GetInt("PlayerLevel");
        if (playerLevel == 0) playerLevel = 1;
        currentEXP = PlayerPrefs.GetInt("CurrentEXP");
        UpdateEXPToNextLevel();
        countBuffPoints = PlayerPrefs.GetInt("CountBuffPoints");
        UpdateEXPToNextLevel();
    }
    protected void UpdateEXPToNextLevel()
    {
        EXPtoNextLevel = START_EXP_VALUE * playerLevel;
    }
    public int GetCountBuffPoints()
    {
        return countBuffPoints;
    }
    private void SaveData()
    {
        PlayerPrefs.SetInt("PlayerLevel",playerLevel);
        PlayerPrefs.SetInt("CurrentEXP",currentEXP);
        PlayerPrefs.SetInt("CountBuffPoints",countBuffPoints);
    }

    public virtual void TakeCountBuffPoints()
    {
        countBuffPoints--;
        SaveData();
    }



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
