using System.Diagnostics;
using System.Threading;
using UnityEngine;
namespace tcDahn
{
    [DefaultExecutionOrder(-50)]
    public abstract class MonoSingleton<T> : MonoBase where T : MonoSingleton<T>
    {
        protected abstract bool PersistAcrossScenes { get; }

        private static T _instance;

        public static bool IsDestroyed { get; private set; }
        public static bool HasInstance => _instance != null && !IsDestroyed;

        public static T Instance
        {
            get
            {
                if (IsDestroyed)
                    return null;

                if (_instance == null)
                    _instance = FindFirstObjectByType<T>();
                return _instance;
            }
        }

        public static T SafeInstance
        {
            get
            {
                if (IsDestroyed)
                    return null;

                if (Instance == null)
                    new GameObject($"[Singleton] {typeof(T).Name}").AddComponent<T>();
                return _instance;
            }
        }

        #region MonoBehavior
        protected virtual void Awake()
        {
            if (_instance == null)
            {
                IsDestroyed = false;
                _instance = this as T;

                if (PersistAcrossScenes)
                {
                    DontDestroyOnLoad(GameObjectCached);
                }
            }
            else if (_instance != this)
            {
                Destroy(GameObjectCached);
            }
        }

        protected virtual void OnDestroy()
        {
            if (_instance != this)
                return;

            _instance = null;
            IsDestroyed = true;
        }
        #endregion
    }
}
