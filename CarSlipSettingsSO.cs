using UnityEngine;

[CreateAssetMenu(fileName = "CarSlipSettingsSO", menuName = "Scriptable Objects/CarSlipSettingsSO")]
public class CarSlipSettingsSO : ScriptableObject
{
    [SerializeField] private float _slipDuration;
    [SerializeField] private float _slipRotationPerSecond;
    [SerializeField] private Vector2 _slipSpeedRange;

    public float SlipDuration => _slipDuration;
    public float SlipRotationPerSecond => _slipRotationPerSecond;
    public Vector2 SlipSpeedRange => _slipSpeedRange;
}
