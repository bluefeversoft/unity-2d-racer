using UnityEngine;

[RequireComponent(typeof(CarCore))]
[RequireComponent(typeof(CarMotor))]
public class CarBounce : MonoBehaviour
{
    private CarCore _core;
    private CarMotor _motor;
    private float _bounceTimer;

    private void Awake()
    {
        _core = GetComponent<CarCore>();
        _motor = GetComponent<CarMotor>();
    }

    public void HitBoundary()
    {
        if (_core.State == CarState.Bouncing) return;

        _motor.Velocity = 0f;
        transform.Rotate(0f, 0f, 180f);
        _bounceTimer = 2f;
        _core.ChangeState(CarState.Bouncing);
    }

    private void FixedUpdate()
    {
        if (_core.State != CarState.Bouncing)
            return;

        _bounceTimer -= Time.fixedDeltaTime;

        if (_bounceTimer < 0f)
            _core.ChangeState(CarState.Driving);
    }
}
