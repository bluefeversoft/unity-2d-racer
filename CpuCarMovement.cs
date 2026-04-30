using UnityEngine;

[RequireComponent(typeof(CarMotor))]
[RequireComponent(typeof(CarCore))]
[RequireComponent(typeof(CarWaypoints))]
public class CpuCarMovement : MonoBehaviour
{
    [SerializeField] private CpuCarProfileSO _profile;

    private CarMotor _motor;
    private CarCore _core;
    private CarWaypoints _carWaypoints;

    private float _targetSpeed;
    private float _allowedMaxSpeed;
    private float _allowedMinSpeed;
    
    private void Awake()
    {
        _motor = GetComponent<CarMotor>();
        _core = GetComponent<CarCore>();
        _carWaypoints = GetComponent<CarWaypoints>();
    }

    private void OnEnable()
    {
        if(_carWaypoints == null) return;
        _carWaypoints.OnWaypointAdvanced += UpdateTarget;
    }

    void Start()
    {
        if (_profile == null)
        {
            Debug.Log($"{name} NO PROFILE!!");
            enabled = false;
            return;
        }

        _allowedMaxSpeed = Random.Range(_profile.MaxSpeedRange.x, _profile.MaxSpeedRange.y);
        _allowedMinSpeed = Random.Range(_profile.MinSpeedRange.x, _profile.MinSpeedRange.y);
    }

    private void OnDisable()
    {
        if(_carWaypoints == null) return;
        _carWaypoints.OnWaypointAdvanced -= UpdateTarget;
    }

    private void UpdateTarget()
    {
        Waypoint wp = _carWaypoints.CurrentWaypoint;
        _targetSpeed = Mathf.Lerp(_allowedMaxSpeed, _allowedMinSpeed, wp.Next.Next.RadiusFactor);
        Debug.Log($"{name} advanced — next corner targetSpeed={_targetSpeed:F2}");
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
            _profile.SteerReaction * dt
        );

        transform.rotation = Quaternion.Euler(0f, 0f, z);
        
        float reaction = 
            _targetSpeed > _motor.Velocity ? _profile.AccelReaction : _profile.BrakeReaction;
        _motor.Velocity = Mathf.Lerp(_motor.Velocity, _targetSpeed, reaction * dt);
        _motor.MoveForward(dt);
    }
}
