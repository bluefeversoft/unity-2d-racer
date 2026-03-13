using UnityEngine;

[RequireComponent(typeof(CarMotor))]
public class PlayerCarMovement : MonoBehaviour
{
    private CarMotor _motor;

    private float _throttle = 0.0f;
    private float _steering = 0.0f;

    private void Awake()
    {
        _motor = GetComponent<CarMotor>();
    }

    private void Start()
    {
        if (GameInput.Instance == null)
        {
            Debug.LogError("GameInput.Instance missing from scene");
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

    private void OnThrottleChanged(float value)
    {
        Debug.Log($"PlayerCarMovement:OnThrottleChanged: {value}");
        _throttle = value;
    }

    private void OnSteeringChanged(float value)
    {
        Debug.Log($"PlayerCarMovement:OnSteeringChanged: {value}");
        _steering = value;
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        _motor.Velocity += _throttle * 3f * dt;
        _motor.MoveForward(dt);
        transform.Rotate(0f, 0f, 400f * dt * _steering);
    }
}
