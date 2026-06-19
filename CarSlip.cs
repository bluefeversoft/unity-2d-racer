using UnityEngine;

[RequireComponent(typeof(CarCore))]
[RequireComponent(typeof(CarMotor))]
public class CarSlip : MonoBehaviour
{
    [SerializeField] private CarSlipSettingsSO _slipSettings;

    private CarCore _core;
    private CarMotor _motor;  

    private Vector2 _slipDirection;
    private float _slipSpeed;
    private float _elapsed;

    private void Awake()
    {
        _core = GetComponent<CarCore>();
        _motor = GetComponent<CarMotor>();

        if (_slipSettings == null)
        {
            Debug.LogError("CarSlipSettingsSO missing", this);
            enabled = false;
            return;
        }
    }
    
    void Start()
    {
        if (GameInput.Instance == null)
        {
            Debug.LogError("GameInput.Instance missing from scene");
            enabled = false;
            return;
        }
        GameInput.Instance.TestPressed += OnTestPressed;
    }

    private void OnDisable()
    {
        if (GameInput.Instance == null) return;
        GameInput.Instance.TestPressed -= OnTestPressed;
    }

    private void OnTestPressed()
    {
        HitOil();
    }

    public void HitOil()
    {
        if (_core.State == CarState.Slipping) return;
        if (_core.State == CarState.Bouncing) return;

        _slipDirection = transform.right;
        _slipSpeed = Random.Range(_slipSettings.SlipSpeedRange.x, _slipSettings.SlipSpeedRange.y);
        _elapsed = 0.0f;

        _motor.Velocity = 0.0f;
        _core.ChangeState(CarState.Slipping);
    }

    private void FixedUpdate()
    {
        if (_core.State != CarState.Slipping) return;
        float dt = Time.fixedDeltaTime;

        _elapsed += dt;

        transform.position += (Vector3)(_slipDirection * _slipSpeed * dt);
        transform.Rotate(0f, 0f, _slipSettings.SlipRotationPerSecond * dt);

        if(_elapsed > _slipSettings.SlipDuration)
        {
            _motor.Velocity = 0.0f;
            _core.ChangeState(CarState.Driving);
        }
    }
}
