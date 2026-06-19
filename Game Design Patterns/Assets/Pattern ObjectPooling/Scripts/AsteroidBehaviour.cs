using UnityEngine;

public class AsteroidBehaviour : MonoBehaviour
{
    private void OnEnable()
    {
        // Debug.Log( gameObject.name + " enabled.");
    }

    private void OnDisable()
    {
        // Debug.Log( gameObject.name + " disabled.");
    }

    private void OnCollisionEnter2D(Collision2D collidedObject)
    {
        if (collidedObject.gameObject.CompareTag("Bullet"))
            gameObject.SetActive(false);
        else if (collidedObject.gameObject.CompareTag("Player"))
            Destroy(collidedObject.gameObject);
    }
    
    private void OnBecameInvisible()
    {
        gameObject.SetActive(false);
    }
}
