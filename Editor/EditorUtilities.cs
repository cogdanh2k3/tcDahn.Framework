// Ported from LazyCoder (MIT) — see THIRD_PARTY_NOTICES.md
using System;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace tcDahn.Editor
{
    public static class EditorUtilities
    {
        #region Data

        [MenuItem("tcDahn/Data/Clear PlayerPrefs", false)]
        private static void ClearPlayerPrefs()
        {
            PlayerPrefs.DeleteAll();

            DDebug.Log($"[{nameof(EditorUtilities)}] PlayerPrefs cleared!");
        }

        // Only the DataBlock save folder: LazyCoder wiped all of persistentDataPath, including third-party SDK files
        [MenuItem("tcDahn/Data/Clear Game Data", false)]
        private static void ClearGameData()
        {
            string path = Path.Combine(Application.persistentDataPath, DataFileHandler.RootFolderName);

            if (Directory.Exists(path))
                Directory.Delete(path, true);

            DDebug.Log($"[{nameof(EditorUtilities)}] Game data cleared: {path}");
        }

        [MenuItem("tcDahn/Data/Clear Caching", false)]
        private static void ClearCache()
        {
            Caching.ClearCache();

            DDebug.Log($"[{nameof(EditorUtilities)}] Caching cleared!");
        }

        [MenuItem("tcDahn/Data/Clear All", false)]
        private static void ClearAll()
        {
            ClearPlayerPrefs();
            ClearGameData();
            ClearCache();
        }

        // LazyCoder used its own EditorFileBrowser; Unity's built-in call opens the folder on both Windows and macOS
        [MenuItem("tcDahn/Data/Open GameData Directory", false)]
        private static void OpenGameData()
        {
            EditorUtility.OpenWithDefaultApp(Application.persistentDataPath);
        }

        #endregion

        #region Game

        private const float SlowTimeScale = 0.1f;

        private static bool _slowed = false;

        [MenuItem("tcDahn/Game/Pause or Resume _F2", false)]
        private static void Pause()
        {
            if (!Application.isPlaying)
                return;

            if (!EditorApplication.isPaused)
            {
                Debug.Break();
            }
            else
            {
                EditorApplication.isPaused = false;
            }
        }

        [MenuItem("tcDahn/Game/Slow or Resume _F3", false)]
        private static void Slow()
        {
            if (!Application.isPlaying)
                return;

            if (_slowed)
            {
                _slowed = false;
                Time.timeScale = 1f;
            }
            else
            {
                _slowed = true;
                Time.timeScale = SlowTimeScale;
            }
        }

        [MenuItem("tcDahn/Game/Reload scene _F5", false)]
        private static void ReloadScene()
        {
            if (!Application.isPlaying)
                return;

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        #endregion

        [MenuItem("tcDahn/Capture Screenshot %_print", false)]
        private static void CaptureScreenshot()
        {
            var currentTime = DateTime.Now;
            var filename = currentTime.ToString(CultureInfo.InvariantCulture).Replace('/', '-').Replace(':', '_') + ".png";
            var path = "Assets/" + filename;

            ScreenCapture.CaptureScreenshot(path);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
