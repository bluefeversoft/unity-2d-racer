using UnityEngine;

[CreateAssetMenu(fileName = "CarBounceSettingsSO", menuName = "Scriptable Objects/CarBounceSettingsSO")]
public class CarBounceSettingsSO : ScriptableObject
{
    [SerializeField] private float _bounceDistance;
    [SerializeField] private float _bounceDuration;
    [SerializeField] private float _bounceRotation;
    [SerializeField] private GameObject _bounceEffect;

    public float BounceDistance => _bounceDistance;
    public float BounceDuration => _bounceDuration;
    public float BounceRotation => _bounceRotation;
    public GameObject BounceEffect => _bounceEffect;
    
}
