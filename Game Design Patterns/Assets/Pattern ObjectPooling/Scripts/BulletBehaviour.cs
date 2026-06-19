using UnityEngine;
using UnityEngine.Pool;

public class BulletBehaviour : MonoBehaviour
{
    [SerializeField] private float speed = 1f;
    [SerializeField] private float disableAfterSeconds = 3f;
    
    public IObjectPool<GameObject> BulletPool { get; set; }

    // Update is called once per frame.
    private void Update()
    {
        transform.position += Vector3.up * (speed * Time.deltaTime);
    }

    public void DeactivateAfterSeconds()
    {
        Invoke(nameof(DisableAfterSeconds), disableAfterSeconds);
    }

    private void DisableAfterSeconds()
    {
        BulletPool.Release(this.gameObject);
    }
}
