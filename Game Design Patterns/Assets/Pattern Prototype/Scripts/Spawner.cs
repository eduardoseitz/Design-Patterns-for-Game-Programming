using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Prototype
{
    public class Spawner : MonoBehaviour
    {
        [SerializeField] private Material[] materials;
        
        private void Update()
        {
            int randomMaterial = Random.Range(0, materials.Length);
            
            if (Random.Range(0, 100) > 95)
            {
                ProcCube.CloneCube(transform.position, materials[randomMaterial]);
            }
        }
    }
}
