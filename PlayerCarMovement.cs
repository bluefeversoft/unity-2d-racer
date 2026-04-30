using System;
using UnityEngine;


[RequireComponent(typeof(CarMotor))]
[RequireComponent(typeof(CarCore))]
public class PlayerCarMovement : MonoBehaviour
{
    [SerializeField] private CarMovementStatsSO _stats;

    private CarMotor _motor;
    private CarCore _core;
    private float _throttle = 0.0f;
    private float _steering = 0.0f;

    private void Awake()
    {
        _motor = GetComponent<CarMotor>();
        _core = GetComponent<CarCore>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GameInput.Instance == null)
        {
            Debug.LogError("GameInput.Instance missing from scene");
            enabled = false;
            return;
        }
        if (_stats == null)
        {
            Debug.LogError("CarMovementStatsSO missing from scene");
            enabled = false;
            return;
        }
        GameInput.Instance.ThrottleChanged += OnThrottleChanged;
        GameInput.Instance.SteeringChanged += OnSteeringChanged;
    }

    private void OnDisable()
    {
        if (GameInput.Instance == null) return;
        GameInput.Instance.ThrottleChanged -= OnThrottleChanged;
        GameInput.Instance.SteeringChanged -= OnSteeringChanged;
    }

    private void OnSteeringChanged(float value)
    {
        //Debug.Log($"PlayerCarMovement:OnSteeringChanged: {value}");
        _steering = value;
    }

    private void OnThrottleChanged(float value)
    {
        //Debug.Log($"PlayerCarMovement:OnThrottleChanged: {value}");
        _throttle = value;
    }

    void FixedUpdate()
    {
        if (_core.State != CarState.Driving) return;

        float dt = Time.fixedDeltaTime;
        if (_throttle > 0f)
            _motor.Velocity += _throttle * dt * _stats.Acceleration;
        else
            _motor.Velocity -= _stats.Friction * dt;

        _motor.Velocity = Mathf.Clamp(_motor.Velocity, 0f, _stats.MaxSpeed);        
        _motor.MoveForward(dt);

        float speedFraction = _motor.Velocity / _stats.MaxSpeed;
        float steerFactor = _stats.SteeringBySpeed.Evaluate(speedFraction) * _stats.SteerStrength;
        transform.Rotate(0f, 0f, _steering * dt * steerFactor);
    }
}
