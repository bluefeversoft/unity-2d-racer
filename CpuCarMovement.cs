using TMPro;
using UnityEngine;

[RequireComponent(typeof(CarMotor))]
[RequireComponent(typeof(CarCore))]
[RequireComponent(typeof(CarWaypoints))]
public class CpuCarMovement : MonoBehaviour
{
    private const float DeviationStepMin  = 0.02f;
    private const float DeviationStepMax  = 0.20f;
    private const float DeviationLimitMin  = 0.1f;
    private const float DeviationLimitMax  = 1.0f;

    [SerializeField] private CpuCarProfileSO _profile;
    [SerializeField] private TextMeshProUGUI _debugLabel;

    private CarMotor _motor;
    private CarCore _core;
    private CarWaypoints _carWaypoints;
    

    private float _targetSpeed;
    private float _allowedMaxSpeed;
    private float _allowedMinSpeed;
    private float _deviationStep;
    private float _deviationLimit;
    private float _deviationWeight;
    
    private void Awake()
    {
        _motor = GetComponent<CarMotor>();
        _core = GetComponent<CarCore>();
        _carWaypoints = GetComponent<CarWaypoints>();
    }

    private void OnEnable()
    {
        if(_carWaypoints == null) return;
        _carWaypoints.WaypointAdvanced += UpdateTarget;

        if(_core == null) return;
        _core.BounceEnded += OnBounceEnded;

        if (_profile == null)
        {
            Debug.Log($"{name} NO PROFILE!!");
            enabled = false;
            return;
        }

        _allowedMaxSpeed = Random.Range(_profile.MaxSpeedRange.x, _profile.MaxSpeedRange.y);
        _allowedMinSpeed = Random.Range(_profile.MinSpeedRange.x, _profile.MinSpeedRange.y);
        _deviationStep = Mathf.Lerp(DeviationStepMax, DeviationStepMin, _profile.Skill);
        _deviationLimit = Mathf.Lerp(DeviationLimitMax, DeviationLimitMin, _profile.Skill);
        _deviationWeight = Random.Range(-_deviationLimit, _deviationLimit);
    }

    private void OnBounceEnded()
    {
        _deviationWeight *= 0.05f;
        _motor.Velocity = 0.0f;
        _carWaypoints.SnapToNearestWaypoint();
    }

    private void OnDisable()
    {
        if(_carWaypoints == null) return;
        _carWaypoints.WaypointAdvanced -= UpdateTarget;
        if(_core == null) return;
        _core.BounceEnded -= OnBounceEnded;
    }

    private void UpdateTarget()
    {
        Waypoint wp = _carWaypoints.CurrentWaypoint;

        float stepChange = Random.Range(-_deviationStep, _deviationStep);
        float newWeight = _deviationWeight + stepChange;

        _deviationWeight = Mathf.Clamp(newWeight, -_deviationLimit, _deviationLimit);
        _carWaypoints.SetWeightedCarTargetPosition(_deviationWeight);
        _targetSpeed = Mathf.Lerp(_allowedMaxSpeed, _allowedMinSpeed, wp.Next.Next.RadiusFactor);
        //Debug.Log($"{name} advanced — next corner targetSpeed={_targetSpeed:F2}");
        UpdateDebugLabel(stepChange);
    }

    private void UpdateDebugLabel(float stepChange)
    {
        if(_debugLabel == null) return;
        _debugLabel.text = $"Waypoint: {_carWaypoints.CurrentWaypoint.Position:F2}\n" + 
            $"Weighted WP: {_carWaypoints.WeightedCurrentPostion:F2}\n" + 
            $"Target Speed: {_targetSpeed:F2}\n" + 
            $"Dev. Weight: {_deviationWeight:F2}\n" + 
            $"Step Change: {stepChange:F2}\n" +
            $"Progress: {_carWaypoints.NormalizedProgress:F2}\n";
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

        Vector2 toTarget = _carWaypoints.WeightedCurrentPostion - (Vector2)transform.position;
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
