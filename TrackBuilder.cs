using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

public class TrackBuilder : MonoBehaviour
{
    [Header("Spline")]
    [SerializeField] private SplineContainer _spline;
    [SerializeField] private float _interval = 0.6f;

    [Header("Curvature")]
    [SerializeField] private float _maxRadius = 10f;
    [SerializeField] private float _minRadius = 1f;
    [SerializeField] private AnimationCurve _radiusCurve;

    [Header("Clearance")]
    [SerializeField] private float _wallSearchDistance = 5f;
    [SerializeField] private float _maxLateralOffset = 1.2f;
    [SerializeField] private float _collisionMargin = 0.02f;
    [SerializeField] private LayerMask _trackLayer;


    private List<Waypoint> _waypoints = new();
    private float _splineLength;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (_spline == null || _spline.Splines.Count == 0)
        {
            Debug.LogError("TrackBuilder: spline is NULL  || _spline.Splines.Count == 0");
            enabled = false;
            return;
        }

        BuildWaypoints();
        ConnectWaypoints();
        ComputeGeometry();

        if (_waypoints.Count == 0)
        {
            Debug.LogError("TrackBuilder: no waypoints built");
            return;
        }

        var allCarWaypoints = FindObjectsByType<CarWaypoints>(FindObjectsSortMode.None);
        foreach (var cw in allCarWaypoints)
        {
            cw.Initialise(_waypoints);
        }
    }

    private void BuildWaypoints()
    {
        _waypoints.Clear();

        _splineLength = _spline.CalculateLength();
        //Debug.Log($"TrackBuilder: spline length={_splineLength:F2}, interval={_interval}");

        float distance = 0f;
        int index = 0;
        while (distance < _splineLength)
        {
            float3 splinePosition = _spline.EvaluatePosition(distance / _splineLength);
            _waypoints.Add(new Waypoint(new Vector2(splinePosition.x, splinePosition.y), index++));
            distance += _interval;
        }

        //Debug.Log($"TrackBuilder: built {_waypoints.Count} waypoints");
    }

    private void ConnectWaypoints()
    {
        int n = _waypoints.Count;
        for (int i = 0; i < n; i++)
        {
            Waypoint wp = _waypoints[i];
            wp.Connect(
                _waypoints[(i - 1 + n) % n], 
                _waypoints[(i+1) % n]
            );
        }
    }

    private void ComputeGeometry()
    {
        for (int i = 0; i < _waypoints.Count; i++)
        {
            Waypoint wp = _waypoints[i];
            float fraction = (i * _interval) / _splineLength;
            ComputeDirections(fraction, out Vector2 leftDir, out Vector2 rightDir);

            float leftClearance = ComputeClearance(wp.Position, leftDir);
            float rightClearance = ComputeClearance(wp.Position, rightDir);
            float turnRadius = CalcTurnRadius(wp);
            float radiusFactor = CalcRadiusFactor(turnRadius);
            wp.Initialise(radiusFactor, turnRadius, leftDir, rightDir, leftClearance, rightClearance);
            Debug.Log(wp);
        }
    }

    private void ComputeDirections(float fraction, out Vector2 left, out Vector2 right)
    {
        float3 tangent = math.normalize(_spline.EvaluateTangent(fraction));
        Vector2 forward = new Vector2(tangent.x, tangent.y);
        left = new Vector2(-forward.y, forward.x);
        right = -left;
    }

    private float ComputeClearance(Vector2 origin, Vector2 dir)
    {
        RaycastHit2D hit = Physics2D.Raycast(origin, dir, _wallSearchDistance, _trackLayer);
        float clearance = hit.collider != null ? hit.distance - _collisionMargin : _wallSearchDistance;
        return Mathf.Clamp(clearance, 0f, _maxLateralOffset);
    }

    private float CalcTurnRadius(Waypoint wp)
    {
        float a = Vector2.Distance(wp.Position, wp.Next.Position);
        float b = Vector2.Distance(wp.Position, wp.Prev.Position);
        float c = Vector2.Distance(wp.Next.Position, wp.Prev.Position);

        float s = (a + b + c) / 2f;
        float area = Mathf.Sqrt(Mathf.Max(0f, s * (s - a) * (s - b) * (s - c)));

        if (Mathf.Approximately(area, 0f))
            return _maxRadius;

        return Mathf.Clamp((a * b * c) / (4f * area), _minRadius, _maxRadius);
    }

    private float CalcRadiusFactor(float radius)
    {
        return _radiusCurve.Evaluate(1f - Mathf.InverseLerp(_minRadius, _maxRadius, radius));
    }

    private void OnDrawGizmos()
    {
        if (_waypoints == null || _waypoints.Count == 0) return;

        foreach (var wp in _waypoints)
        {
            wp.DrawGizmos();
        }
    }
}
