using UnityEngine;
using UnityEngine.Splines;

public class SplineWalker2D : MonoBehaviour
{
    [SerializeField] private SplineContainer _spline;
    [SerializeField] private float _speed;

    private float _distance;
    private float _splineLength;
    
    void Awake()
    {
        _splineLength = _spline.CalculateLength();
        _distance = Random.value * _splineLength;
    }

    // Update is called once per frame
    void Update()
    {
        _distance += _speed * Time.deltaTime;
        _distance %= _splineLength;
        transform.position = _spline.EvaluatePosition(_distance / _splineLength);

    }
}
