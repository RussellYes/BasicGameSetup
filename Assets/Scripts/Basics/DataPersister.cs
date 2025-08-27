using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;

public class DataPersister : MonoBehaviour
{
    public static event Action InitializationComplete;

    public static DataPersister Instance;
    public GameData CurrentGameData { get; private set; }

    private void OnEnable()
    {
        SettingsUI.NewGameEvent += StartNewGame;
    }
    private void OnDisable()
    {
        SettingsUI.NewGameEvent -= StartNewGame;
        
    }
    void OnApplicationQuit()
    {
        SaveCurrentGame();
        Debug.Log("DataPersister - Save OnAplicationQuit");
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            // App is being paused (user switched away or got a call)
            Debug.Log("DataPersister - OnApplicationPause - Game saved");
            SaveCurrentGame();
        }
        else
        {
            // App is being unpaused (user returned)
            Debug.Log("DataPersister - OnApplicationPause - Game unpaused");
        }
    }

    void Awake()
    {
        Debug.Log("DataPersister - Awake");
        if (Instance == null)
        {
            Debug.Log("DataPersister - Instance is null, setting this as instance.");
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Debug.Log("DataPersister - Duplicate instance found, destroying this one.");
            Destroy(gameObject);

        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(DelayedInitialization());
    }

    IEnumerator DelayedInitialization()
    {
        yield return new WaitForEndOfFrame(); // Wait one frame
        Debug.Log("DataPersister DelayedInitialization");
        LoadOrInitialize();
    }

    public void LoadOrInitialize()
    {
        bool saveExists = SaveSystem.SaveExists();
        Debug.Log($"DataPersister - LoadOrInitialize - Save exists: {saveExists}");

        // Only load if save exists, otherwise create new data
        if (saveExists)
        {
            CurrentGameData = SaveSystem.LoadGame();
            Debug.Log($"DataPersister - Loaded existing GameData");
        }
        else
        {
            Debug.Log("DataPersister - Creating new GameData (no save exists)");
            CurrentGameData = new GameData();
            CurrentGameData.ResetDataOnNewGame(); // Explicitly reset
        }

        // Ensure all dictionaries and lists are initialized
        CurrentGameData.playerData ??= new List<PlayerSaveData>();
        Debug.Log("DataPersister - Game initialization complete");
        InitializationComplete?.Invoke();
    }

    public void SaveCurrentGame()
    {
        UpdateGameData();
        SaveSystem.SaveGame(CurrentGameData);
        Debug.Log("DataPersister - SaveCurrentGame");
    }


    void UpdateGameData()
    {
        Debug.Log("DataPersister - Updating game data");
        // ToDo: add any additional logic needed to update game data before saving
    }


    public void StartNewGame()
    {
        Debug.Log("DataPersister - Starting new game");

        // Create new data and reset it
        CurrentGameData = new GameData();
        CurrentGameData.ResetDataOnNewGame();

        // Delete old save and save new data
        SaveSystem.DeleteSave();
        SaveCurrentGame();
        LoadOrInitialize();
        Debug.Log("DataPersister - New game started successfully");
    }


}