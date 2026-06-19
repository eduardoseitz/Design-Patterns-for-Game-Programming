using UnityEngine;
using Random = UnityEngine.Random;

namespace JanesWorld
{
    public class ItemsSpawner : MonoBehaviour
    {
        [SerializeField] 
        private float eggAmount = 250;
        [SerializeField] 
        private GameObject eggPrefab;
        [SerializeField] 
        private float giftBoxAmount = 250;
        [SerializeField] 
        private GameObject giftBoxPrefab;
        [SerializeField]
        private Terrain terrain;
        
        private TerrainData _terrainData;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            _terrainData = terrain.terrainData;

            SpawnItems();
        }

        private void SpawnItems()
        {
            for (int e = 0; e < eggAmount; e++)
                SpawnEggAtRandomTerrainPosition();
            
            for (int b = 0; b < giftBoxAmount; b++)
                SpawnGiftBoxAtRandomTerrainPosition();
        }

        private void SpawnEggAtRandomTerrainPosition()
        {
            // Pick a random position on the terrain.
            float randomXPosition = Random.Range(0, _terrainData.size.x);
            float randomZPosition = Random.Range(0, _terrainData.size.z);
            Vector3 eggPosition = new(randomXPosition, 0, randomZPosition);
            float yPosition = (int)terrain.SampleHeight(eggPosition) + 0.25f;
            eggPosition = new Vector3(randomXPosition, yPosition, randomZPosition);

            // Spawn the egg in the new position.
            GameObject newEgg = Instantiate(eggPrefab, transform);
            newEgg.transform.position = eggPosition;
        }
        
        private void SpawnGiftBoxAtRandomTerrainPosition()
        {
            // Pick a random position on the terrain.
            float randomXPosition = Random.Range(0, _terrainData.size.x);
            float randomZPosition = Random.Range(0, _terrainData.size.z);
            Vector3 giftBoxPosition = new(randomXPosition, 0, randomZPosition);
            float yPosition = (int)terrain.SampleHeight(giftBoxPosition) + 0.2f;
            giftBoxPosition = new Vector3(randomXPosition, yPosition, randomZPosition);

            // Spawn the gift box in the new position.
            GameObject newGiftBox = Instantiate(giftBoxPrefab, transform);
            newGiftBox.transform.position = giftBoxPosition;
        }
    }
}
