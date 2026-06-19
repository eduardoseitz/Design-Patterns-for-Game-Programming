using UnityEngine;
using UnityEngine.Pool;

namespace DevPenguin.Utilities
{
    [System.Serializable]
    public class ObjectPool : MonoBehaviour
    {
        #region Declarations
		
        [SerializeField] private GameObject prefab;
        // Checks if returning an object that is already back in the pool.
        [SerializeField] private bool poolCollectionCheck = true;
        [SerializeField] private int minPoolSize = 100;
        [SerializeField] private int maxPoolSize = 1000;
        
        public IObjectPool<GameObject> Pool { get; private set; }
        
        #endregion

    }
}