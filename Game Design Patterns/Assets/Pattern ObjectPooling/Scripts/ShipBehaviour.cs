using System;
using DevPenguin.Utilities;
using UnityEngine;

[RequireComponent(typeof(ObjectPoolController))]
public class ShipBehaviour : MonoBehaviour
{
    [SerializeField] private float speed = 10.0f;
    [SerializeField] private bool limitMovementToScreenBounds = true;
    [SerializeField] private float horizontalLimit;
    [SerializeField] private float verticalLimit;
    [SerializeField] private Transform weaponLocation;

    private ObjectPoolController _bulletObjectPool;
    private float _horizontalMovement; 
    private float _verticalMovement;

    private void Awake()
    {
        _bulletObjectPool = GetComponent<ObjectPoolController>();
    }

    public void Move()
    {
        float translation = Input.GetAxis("Horizontal") * speed;
        translation *= Time.deltaTime;
        transform.Translate(translation, 0, 0);
    }

    public void Fire()
    {
        // Retrieve bullet from pool.
        GameObject _bullet = _bulletObjectPool.Pool.Get();
        _bullet.GetComponent<BulletBehaviour>().BulletPool = _bulletObjectPool.Pool;
        
        // Check if bullet is null.
        if (!_bullet) return;
        _bullet.transform.SetPositionAndRotation(weaponLocation.transform.position, weaponLocation.transform.rotation);
        _bullet.GetComponent<BulletBehaviour>().DeactivateAfterSeconds();
    }

    public void Move(Vector2 movement)
    {
        _horizontalMovement = transform.position.x + movement.x * speed * Time.deltaTime;
        _verticalMovement = transform.position.y + movement.y * speed * Time.deltaTime;
        if (limitMovementToScreenBounds)
        {
            _horizontalMovement = Mathf.Clamp(_horizontalMovement, -horizontalLimit, horizontalLimit);
            _verticalMovement = Mathf.Clamp(_verticalMovement, -verticalLimit, verticalLimit);
        }
        transform.position = new Vector3(_horizontalMovement, _verticalMovement, 0);
    }
}