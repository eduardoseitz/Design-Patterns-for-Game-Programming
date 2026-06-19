using UnityEngine;
using UnityEngine.Pool;

namespace DevPenguin.Utilities
{
    public class ObjectPoolController : MonoBehaviour
    {
        #region Declarations
		
        [SerializeField] private GameObject prefab;
        // Checks if returning an object that is already back in the pool.
        [SerializeField] private bool poolCollectionCheck = true;
        [SerializeField] private int minPoolSize = 100;
        [SerializeField] private int maxPoolSize = 1000;
        
        public IObjectPool<GameObject> Pool { get; private set; }
        
        #endregion

        #region Mono Behaviour Methods
        /// <summary>
        /// Awake is called when the script instance is being loaded, before Start.
        /// </summary>
        private void Awake()
        {
            // Setup pool.
            Pool = new ObjectPool<GameObject>(AddItemToPool, OnGetFromPool, OnReleaseFromPool, OnItemDestroyedFromPool, poolCollectionCheck, minPoolSize, maxPoolSize);
        }

        #endregion

        #region HelperMethods

        #region Object Pool

        // Invoked when creating an item to populate the object pool.
        private GameObject AddItemToPool()
        {
            GameObject _newBullet = Instantiate(prefab);
        
            return _newBullet;
        }

        // Invoked when retrieving the next item from the object pool
        private void OnGetFromPool(GameObject poolItem)
        {
            poolItem.gameObject.SetActive(true);
        }

        // Invoked when returning an item to the object pool.
        private void OnReleaseFromPool(GameObject poolItem)
        {
            poolItem.gameObject.SetActive(false);
        }

        // Invoked when reached the maximum pool size.
        private void OnItemDestroyedFromPool(GameObject poolItem)
        {
            Destroy(poolItem);
        }

        #endregion
        
        #endregion
    }
}
