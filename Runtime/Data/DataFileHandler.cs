// Ported from LazyCoder (MIT) — see THIRD_PARTY_NOTICES.md
using System;
using System.IO;
using UnityEngine;

namespace tcDahn
{
    /// <summary>
    /// Files live at persistentDataPath/RootFolderName/filePath, without extension (same layout as LazyCoder.Data).
    /// </summary>
    public static class DataFileHandler
    {
        /// <summary>Set to "LazyCoder.Data" before the first load to keep reading saves written by LazyCoder.</summary>
        public static string RootFolderName = "tcDahn.Data";

        private static string GetDevicePath(string filePath)
        {
            return Path.Combine(Application.persistentDataPath, RootFolderName, filePath);
        }

        private static string GetProjectPath(string filePath)
        {
            return Path.Combine(Application.dataPath, filePath);
        }

        public static void SaveToDevice<T>(T data, string filePath) where T : class
        {
            Save(data, GetDevicePath(filePath));
        }

        public static T LoadFromDevice<T>(string filePath) where T : class
        {
            return Load<T>(GetDevicePath(filePath));
        }

        public static void DeleteInDevice(string filePath)
        {
            Delete(GetDevicePath(filePath));
        }

        private static void Save<T>(T data, string path) where T : class
        {
            try
            {
                byte[] bytes = DataSerializer.Serialize(data);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllBytes(path, bytes);
            }
            catch (Exception e)
            {
                DDebug.LogError($"[{nameof(DataFileHandler)}] Save failed: {path}\n{e}");
            }
        }

        private static T Load<T>(string path) where T : class
        {
            // No file yet (first run): the caller creates a new instance
            if (!File.Exists(path))
                return null;

            try
            {
                return DataSerializer.Deserialize<T>(File.ReadAllBytes(path));
            }
            catch (Exception e)
            {
                DDebug.LogError($"[{nameof(DataFileHandler)}] Load failed: {path}\n{e}");
                return null;
            }
        }

        private static void Delete(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (Exception e)
            {
                DDebug.LogError($"[{nameof(DataFileHandler)}] Delete failed: {path}\n{e}");
            }
        }
    }
}
