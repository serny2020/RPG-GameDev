using System;
using System.IO;
using UnityEngine;

public class FileDataHandler
{
    private string fullPath;
    private bool encrpyData;
    private string codeWord = "unityshawndev.proj"; // to encrypt json file

    public FileDataHandler(string dataDirPath, string dataFileName, bool encryptData)
    {
        fullPath = Path.Combine(dataDirPath, dataFileName);
        encrpyData = encryptData;
    }

    // serialize data : save gameData to local file system in json format
    public void SaveData(GameData gameData)
    {
        try
        {
            // 1. Create directory if it doesn't exist
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            // 2. Convert GameData to JSON string
            var dataToSave = JsonUtility.ToJson(gameData, true);

            if (encrpyData)
                dataToSave = EncryptDecrypt(dataToSave);

            // 3. Open/create a new file
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                // 4. Write the JSON text to the file
                using (var write = new StreamWriter(stream))
                {
                    write.Write(dataToSave);
                }
            }
        }

        catch (Exception e)
        {
            // Log any error that happens
            Debug.LogError("Error on trying to save data to file: " + fullPath + "\n" + e);
        }
    }

    // deserialized data : read data from file system to game, by converting json to gameData object
    public GameData LoadData()
    {
        GameData loadData = null;

        //  1. Check if the save file exists
        if (File.Exists(fullPath))
            try
            {
                var dataToLoad = "";

                //  2. Open the file 
                using (var stream = new FileStream(fullPath, FileMode.Open))
                {
                    // 3. Read file's text content
                    using (var reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                }

                if (encrpyData)
                    dataToLoad = EncryptDecrypt(dataToLoad);

                // 4. Convert the JSON string back into a GameData object
                loadData = JsonUtility.FromJson<GameData>(dataToLoad);
            }

            catch (Exception e)
            {
                // Log any error that happens
                Debug.LogError("Error on trying to load data from file: " + fullPath + "\n" + e);
            }

        return loadData;
    }

    // delete saved file
    public void Delete()
    {
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }


    private string EncryptDecrypt(string data)
    {
        var modifedData = "";

        for (var i = 0; i < data.Length; i++) modifedData += (char)(data[i] ^ codeWord[i % codeWord.Length]);

        return modifedData;
    }
}