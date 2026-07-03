using System;
using System.IO;
using CultivationGame.Domain;
using UnityEngine;

namespace CultivationGame.Infrastructure
{
    public sealed class LocalSaveRepository
    {
        private const string SaveFileName = "save_slot_0.json";

        public string SavePath
        {
            get { return Path.Combine(Application.persistentDataPath, SaveFileName); }
        }

        public GameSaveData LoadOrCreate()
        {
            if (!File.Exists(SavePath))
            {
                return new GameSaveData();
            }

            try
            {
                var json = File.ReadAllText(SavePath);
                var data = JsonUtility.FromJson<GameSaveData>(json);
                return data ?? new GameSaveData();
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Failed to load save, creating a new one. " + exception.Message);
                return new GameSaveData();
            }
        }

        public void Save(GameSaveData data)
        {
            var directory = Path.GetDirectoryName(SavePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
        }

        public void Reset()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }
    }
}
