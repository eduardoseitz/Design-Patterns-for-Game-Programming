using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class AsteroidSpawner : MonoBehaviour
{
    [SerializeField] private float spawnEverySeconds = 1;
    [SerializeField] private int maxSpawnAmount = 5;
    [SerializeField] private float horizontalSpawnDistance = 3;
    [SerializeField] private float verticalSpawnDistance = 1;
    [SerializeField] private float maxScaleAmount = 0.25f;
    [SerializeField] private GameObject asteroidPrefab;
    [SerializeField] private int asteroidPoolMinSize = 10;
    [SerializeField] private int asteroidPoolMaxSize = 100;
    [SerializeField] private List<GameObject> _asteroidPool = new(); //

    private void Awake()
    {
        SetupAsteroidPool();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        InvokeRepeating(nameof(SpawnAsteroid), spawnEverySeconds, spawnEverySeconds);
    }

    private void SpawnAsteroid()
    {
        int _randomSpawnAmount = Random.Range(1, maxSpawnAmount);
        for (int i = 0; i < _randomSpawnAmount; i++)
        {
            // Get random start values.
            float _randomHorizontalPosition = transform.position.x + Random.Range(-horizontalSpawnDistance, horizontalSpawnDistance);
            float _randomVerticalPosition = transform.position.y + Random.Range(0, verticalSpawnDistance);
            float _randomScale = 1 + Random.Range(-maxScaleAmount, maxScaleAmount);
            
            // Get a asteroid from the pool and set it up.
            AsteroidBehaviour _asteroid = GetAsteroidFromPool();
            _asteroid.transform.SetPositionAndRotation(new Vector3(_randomHorizontalPosition, _randomVerticalPosition, 0), Quaternion.identity);
            _asteroid.transform.localScale *= _randomScale;
            _asteroid.gameObject.SetActive(true);
        }
    }

    private void SetupAsteroidPool()
    {
        for (int i = 0; i < asteroidPoolMinSize; i++)
        {
            // Instantiate a new asteroid.
            AddNewAsteroidToPool();
        }
    }

    private void AddNewAsteroidToPool()
    {
        // Limit pool size.
        if (_asteroidPool.Count >= asteroidPoolMaxSize)
            return;
        
        // Instantiate a new asteroid.
        AsteroidBehaviour _newAsteroid = Instantiate(asteroidPrefab).GetComponent<AsteroidBehaviour>();
        _newAsteroid.gameObject.SetActive(false);
        _newAsteroid.gameObject.name += $" ({_asteroidPool.Count})";
        _asteroidPool.Add(_newAsteroid.gameObject);
        
        // Debug.Log("New asteroid " + _newAsteroid.name + " instantiated");
    }

    private AsteroidBehaviour GetAsteroidFromPool()
    {
        // Retrieve an unused asteroid.
        foreach (GameObject _asteroid in _asteroidPool)
        {
            if (!_asteroid.activeInHierarchy)
                return _asteroid.GetComponent<AsteroidBehaviour>();
        }

        // If there is none create one.
        AddNewAsteroidToPool();
        return _asteroidPool[_asteroidPool.Count-1].GetComponent<AsteroidBehaviour>();
    }
}
