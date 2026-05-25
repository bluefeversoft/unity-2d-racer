using UnityEngine;

[CreateAssetMenu(fileName = "CpuCarProfileSO", menuName = "Scriptable Objects/CpuCarProfileSO")]
public class CpuCarProfileSO : ScriptableObject
{
    [Range(0.1f, 1.0f)]
    [SerializeField] private float _skill = 0.7f;
    [SerializeField] private Vector2 _maxSpeedRange = new Vector2(4.0f,6.0f);
    [SerializeField] private Vector2 _minSpeedRange = new Vector2(1.5f,2.0f);
    [SerializeField] private float _steerReaction = 11f;
    [SerializeField] private float _accelReaction = 2.0f;
    [SerializeField] private float _brakeReaction = 2.0f;

    public float Skill => _skill;
    public float AccelReaction => _accelReaction;
    public float SteerReaction => _steerReaction;
    public float BrakeReaction => _brakeReaction;
    public Vector2 MinSpeedRange => _minSpeedRange;
    public Vector2 MaxSpeedRange => _maxSpeedRange;
    
}
