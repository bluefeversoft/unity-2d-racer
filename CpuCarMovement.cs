using UnityEngine;


[RequireComponent(typeof(CarMotor))]
[RequireComponent(typeof(CarCore))]
[RequireComponent(typeof(CarWaypoints))]
public class CpuCarMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 0.5f;
    [SerializeField] private float _steerStrength = 6f;

    private CarCore _core;
    private CarMotor _motor;
    private CarWaypoints _carWaypoints;

    private void Awake()
    {
        _core = GetComponent<CarCore>();
        _motor = GetComponent<CarMotor>();
        _carWaypoints = GetComponent<CarWaypoints>();
    }

    private void FixedUpdate()
    {
        if (_carWaypoints.CurrentWaypoint == null) return;

        if (_core.State != CarState.Driving) return;

        MoveTowardsTarget();
    }

    private void MoveTowardsTarget()
    {
        float dt = Time.fixedDeltaTime;
        Vector2 toTarget = _carWaypoints.CurrentWaypoint.Position - (Vector2)transform.position;
        float targetAngle = Vector2.SignedAngle(Vector2.right, toTarget);

        float z = Mathf.LerpAngle(
            transform.eulerAngles.z,
            targetAngle,
            dt
        );
        transform.rotation = Quaternion.Euler(0f, 0f, z);
        
        _motor.Velocity = _speed;
        _motor.MoveForward(dt);
    }
}
