using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(ShipBehaviour))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionReference moveInput;
    [SerializeField] private InputActionReference fireInput;
    [SerializeField] private float fireRatePerSecond = 0.5f;
    
    private ShipBehaviour _shipBehaviour;
    private float _lastTimeWasFired;

    private void OnDisable()
    {
        AsteroidGameManager.Instance.GameOver();
    }

    private void Awake()
    {
        _shipBehaviour = GetComponent<ShipBehaviour>();
    }

    // Update is called once per frame
    private void Update()
    {
        Move();
        Fire();
    }

    private void Move()
    {
        _shipBehaviour.Move(moveInput.action.ReadValue<Vector2>());
    }
    
    private void Fire()
    {
        if (fireInput.action.IsPressed() && Time.time > _lastTimeWasFired + 1/fireRatePerSecond)
        {
            _shipBehaviour.Fire();
            _lastTimeWasFired = Time.time;
        }
    }
}
