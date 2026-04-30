using UnityEngine;

[CreateAssetMenu(fileName = "CarMovementStatsSO", menuName = "Scriptable Objects/CarMovementStatsSO")]
public class CarMovementStatsSO : ScriptableObject
{
    [SerializeField] private float _acceleration;
    [SerializeField] private float _friction;    
    [SerializeField] private float _maxSpeed;
    [SerializeField] private float _steerStrength;
    [SerializeField] private AnimationCurve _steeringBySpeed;


    public float Acceleration => _acceleration;
    public float Friction => _friction;
    public float MaxSpeed => _maxSpeed;
    public float SteerStrength => _steerStrength;
    public AnimationCurve SteeringBySpeed => _steeringBySpeed;
}
