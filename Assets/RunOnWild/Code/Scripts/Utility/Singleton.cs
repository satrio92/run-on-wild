using UnityEngine;

namespace Game.Utility
{
    /// <summary>
    /// Generic base class untuk membuat MonoBehaviour singleton.
    /// Pakai ini untuk manager yang cuma boleh ada satu instance di scene,
    /// contoh: GameManager, PlayerStats, PlayerInventory.
    /// </summary>
    public class Singleton<T> : MonoBehaviour where T : Component
    {
        private static T _instance;

        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<T>();

                    if (_instance == null)
                    {
                        GameObject singletonObject = new GameObject(typeof(T).Name);
                        _instance = singletonObject.AddComponent<T>();
                    }
                }

                return _instance;
            }
        }

        // Override method ini kalau child class butuh Awake sendiri,
        // tapi tetap panggil base.Awake() di dalamnya.
        protected virtual void Awake()
        {
            if (_instance == null)
            {
                _instance = this as T;
                // Kalau butuh persist antar scene, uncomment baris di bawah:
                // DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }
    }
}