using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;

    private FileDataHandler dataHandler;
    private GameData gameData;
    private List<ISaveable> allSaveables;

    [SerializeField] private string fileName = "unityshawndev.json";
    [SerializeField] private bool encryptData = true;

    private void Awake()
    {
        instance = this;
    }

    private IEnumerator Start()
    {
        Debug.Log(Application.persistentDataPath); // show saving file path
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encryptData);
        allSaveables = FindISaveables(); // get ISaveable object

        yield return new WaitForSeconds(.01f); // ensure save is called after all the others 
        LoadGame();
    }

// Loads game data from disk and applies it to all saveable objects in the scene
    private void LoadGame()
    {
        // Attempt to load saved data from file via the data handler
        // This should return a GameData object if a save exists,
        // or null if no save file has been created yet
        gameData = dataHandler.LoadData();

        // If no save file exists (first launch or deleted save),
        // create a fresh GameData instance with default values
        if (gameData == null)
        {
            Debug.Log("No save data found, creating new save!");

            // Initialize new game data so the game can start with defaults
            gameData = new GameData();

            // Exit early — nothing to load into objects yet
            // because this is effectively a new game
            return;
        }

        // If we reach here, a save file was found.
        // Tell every saveable object to load its own data
        // from the shared GameData container.
        foreach (var saveable in allSaveables)
            saveable.LoadData(gameData);
    }

    public void SaveGame()
    {
        foreach (var saveable in allSaveables)
            // If Object is of type ISaveable, it should have SaveData method 
            saveable.SaveData(ref gameData);
        // serialize data to json
        dataHandler.SaveData(gameData);
    }

    public GameData GetGameData()
    {
        return gameData;
    }

    [ContextMenu("*** Delete save data ***")] // be able to call method in unity ui context menu
    // Deletes the current save file from disk
    public void DeleteSaveData()
    {
        // Create a FileDataHandler instance that knows where the save file lives.
        // Application.persistentDataPath is Unity's platform-safe folder
        // for storing save files (works on PC, mobile, consoles, etc.)
        dataHandler = new FileDataHandler(
            Application.persistentDataPath,  // folder location for saves
            fileName,                        // name of the save file
            encryptData                      // whether the file uses encryption
        );

        // Call Delete() to remove the save file from disk.
        // After this, loading will behave like a fresh game.
        dataHandler.Delete();
    }

    // save game when quit
    private void OnApplicationQuit()
    {
        SaveGame();
    }

    // traverse all object in game and put object of type ISaveable to a list
    private List<ISaveable> FindISaveables()
    {
        return
            FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .OfType<ISaveable>()
                .ToList();
    }
}