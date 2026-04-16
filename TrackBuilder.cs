using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

public class TrackBuilder : MonoBehaviour
{
    [SerializeField] private SplineContainer _spline;
    [SerializeField] private float _interval = 0.6f;

    private List<Waypoint> _waypoints = new();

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

        if (_waypoints.Count == 0)
        {
            Debug.LogError("TrackBuilder: no waypoints built");
            return;
        }

        var allCarWaypoints = FindObjectsByType<CarWaypoints>(FindObjectsSortMode.None);
        foreach (var cw in allCarWaypoints)
            cw.Initialise(_waypoints);
    }

    private void BuildWaypoints()
    {
        _waypoints.Clear();

        float length = _spline.CalculateLength();
        Debug.Log($"TrackBuilder: spline length={length:F2}, interval={_interval}");

        float distance = 0f;
        while (distance < length)
        {
            float3 splinePosition = _spline.EvaluatePosition(distance / length);
            _waypoints.Add(new Waypoint(new Vector2(splinePosition.x, splinePosition.y)));
            distance += _interval;
        }

        Debug.Log($"TrackBuilder: built {_waypoints.Count} waypoints");
    }

    private void ConnectWaypoints()
    {
        for (int i = 0; i < _waypoints.Count; i++)
        {
            Waypoint wp = _waypoints[i];
            wp.SetNext(_waypoints[(i+1) % _waypoints.Count]);
        }
    }

    private void OnDrawGizmos()
    {
        if (_waypoints == null || _waypoints.Count == 0) return;

        foreach (var wp in _waypoints)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(wp.Position, 0.15f);

            Gizmos.color = Color.white;
            Gizmos.DrawLine(wp.Position, wp.Next.Position);

        }
    }
}
