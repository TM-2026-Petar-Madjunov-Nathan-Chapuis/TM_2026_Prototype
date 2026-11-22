using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TM.Saving
{
    public class SaveSlotManager : MonoBehaviour
    {
        public static SaveSlotManager Instance { get; private set; }

        public string CurrentSaveFile { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) //cf. input manager
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject); //must persist through scenes.
        }

        public void SelectSaveFile(string fileName)
        {
            CurrentSaveFile = fileName;
            SceneManager.LoadScene(1);
        }
        public bool renameSaveFile(string originalName, string newName)
        {
            if (string.IsNullOrWhiteSpace(newName)) return false;

            foreach (char invalidCharacter in Path.GetInvalidFileNameChars())
            {
                if (newName.Contains(invalidCharacter)) return false;
            }

            string oldPath = Path.Combine(Application.persistentDataPath, originalName + ".json");
            string newPath = Path.Combine(Application.persistentDataPath, newName + ".json");

            if (!File.Exists(oldPath) || File.Exists(newPath)) return false;

            File.Move(oldPath, newPath);
            return true;
        }
        public void DeleteSaveFile(string fileName)
        {
            string path = Path.Combine(Application.persistentDataPath, fileName + ".json");

            if (File.Exists(path)) File.Delete(path);

            if (CurrentSaveFile == fileName) CurrentSaveFile = null;
        }
        public string[] GetAllSaveFiles()
        {
            string[] paths = Directory.GetFiles(Application.persistentDataPath, "*.json");
            string[] fileNames = new string[paths.Length];

            for (int i = 0; i < paths.Length; i++)
            {
                fileNames[i] = Path.GetFileNameWithoutExtension(paths[i]);
                Debug.Log(fileNames[i]);
            }
            return fileNames;
        }

        public SaveFile GetSaveFileInfo(string fileName)
        {
            string path = Path.Combine(Application.persistentDataPath, fileName + ".json");

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                SaveFile saveFile = JsonConvert.DeserializeObject<SaveFile>(json);
                return saveFile;
            } 
            return null;
        }
        public bool CreateSaveFile(string fileName)
        {
            foreach (char invalidCharacter in Path.GetInvalidFileNameChars()) //check if it has wrong characters.
            {
                if (fileName.Contains(invalidCharacter))
                    return false;
            }
            
            string path = Path.Combine(Application.persistentDataPath, fileName + ".json");

            if (File.Exists(path)) return false;

            DateTime nowUtc = DateTime.UtcNow;
            SaveFile newSaveFile = new SaveFile
            {
                saveData = new List<SaveData>(),
                createdAtUtc = nowUtc,
                lastSavedAtUtc = nowUtc,
                totalPlaySeconds = 0,
            };

            string json = JsonConvert.SerializeObject(newSaveFile);
            File.WriteAllText(path, json);

            return true;
        }
    }
}