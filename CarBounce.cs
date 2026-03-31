using UnityEngine;

[RequireComponent(typeof(CarCore))]
[RequireComponent(typeof(CarMotor))]
public class CarBounce : MonoBehaviour
{
    [SerializeField] private CarBounceSettingsSO _bounceSettings;

    private CarCore _core;
    private CarMotor _motor;

    private Vector3 _startPos;
    private Vector3 _targetPos;

    private float _startRotation;
    private float _targetRotation;

    private float _elapsed;

    private ParticleSystem _bounceParticle;

    private void Awake()
    {
        _core = GetComponent<CarCore>();
        _motor = GetComponent<CarMotor>();

        if (_bounceSettings == null)
        {
            Debug.LogError("CarBounceSettingsSO missing", this);
            enabled = false;
            return;
        }
    }

    private void Start()
    {
        if (_bounceSettings.BounceEffect != null)
        {
            var fx = Instantiate(
                _bounceSettings.BounceEffect,
                transform.position,
                Quaternion.identity,
                transform
            );
            _bounceParticle = fx.GetComponent<ParticleSystem>();
            if(_bounceParticle == null) enabled = false;
        }
    }

    public void HitBoundary(Vector3 directionToPath)
    {
        if (_core.State == CarState.Bouncing)
            return;

        if (directionToPath.sqrMagnitude < 0.0001f)
            return;

        _motor.Velocity = 0f;

        _startPos = transform.position;
        _targetPos = _startPos + directionToPath * _bounceSettings.BounceDistance;

        _startRotation = transform.eulerAngles.z;
        _targetRotation = _startRotation + _bounceSettings.BounceRotation;

        _elapsed = 0f;

        _bounceParticle.Play();

        _core.ChangeState(CarState.Bouncing);
    }

    private void FixedUpdate()
    {
        if (_core.State != CarState.Bouncing)
            return;

        _elapsed += Time.fixedDeltaTime;
        float frac = Mathf.Clamp01(_elapsed / _bounceSettings.BounceDuration);

        transform.position = Vector3.Lerp(_startPos, _targetPos, frac);

        float newZ = Mathf.Lerp(_startRotation, _targetRotation, frac);
        transform.rotation = Quaternion.Euler(0f, 0f, newZ);

        if (frac >= 1f)
        {
            _core.ChangeState(CarState.Driving);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.25f);
    }
}
