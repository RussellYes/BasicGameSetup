using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class GameData
{
    [Header("Player Data")]
    public List<PlayerSaveData> playerData;

    // Empty constructor for loading
    public GameData()
    {
        playerData = new List<PlayerSaveData>();
        // Initialize first player data with default values
        playerData.Add(new PlayerSaveData()
        {
            // "playerMoney = 0," is an example of how to add default values on start
            playerMoney = 0,
        });
    }

    public void ResetDataOnNewGame()
    {
        // Reset player data
        playerData.Clear();
        playerData.Add(new PlayerSaveData()
        {
            // "playerMoney = 0," is an example of how to add default values on reset
            playerMoney = 0,
        });
    }
}


[System.Serializable]
public class PlayerSaveData
{
    [Header("Player Data")]
    // "public float playerMoney" is an example of how to add variables to save and load
    public float playerMoney;
}


