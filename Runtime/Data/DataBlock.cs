// Ported from LazyCoder (MIT) — see THIRD_PARTY_NOTICES.md
using System;

namespace tcDahn
{
    /// <summary>
    /// Subclasses must be [Serializable] (JSON) or [MemoryPackable] partial (TCDAHN_MEMORYPACK).
    /// </summary>
    [Serializable]
    public class DataBlock<T> where T : DataBlock<T>
    {
        private static T _instance;

        // Full type name (e.g. "Game.DataCage"), as LazyCoder.Data, so existing save files keep their name
        private static string Key => typeof(T).ToString();

        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = DataFileHandler.LoadFromDevice<T>(Key) ?? (T)Activator.CreateInstance(typeof(T));
                    _instance.Init();
                }
                return _instance;
            }
        }

        /// <summary>
        /// Runs once after the data is loaded or created: set defaults here and call base.Init().
        /// Keep it protected and named Init: callers may invoke it through reflection.
        /// </summary>
        protected virtual void Init()
        {
            // MonoCallback is destroyed when leaving Play Mode: recreating it then would leak a GameObject
            if (MonoCallback.IsDestroyed)
                return;

            MonoCallback callback = MonoCallback.SafeInstance;
            callback.EventApplicationPause += MonoCallback_EventApplicationPause;
            callback.EventApplicationFocus += MonoCallback_EventApplicationFocus;
            callback.EventApplicationQuit += Save;
        }

        private void MonoCallback_EventApplicationPause(bool paused)
        {
            if (paused)
                Save();
        }

        private void MonoCallback_EventApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                Save();
        }

        public static void Save()
        {
            DataFileHandler.SaveToDevice(Instance, Key);
        }

        public static void Delete()
        {
            _instance = null;
            DataFileHandler.DeleteInDevice(Key);
        }
    }
}
