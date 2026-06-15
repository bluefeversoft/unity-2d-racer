using System;
using System.Collections.Generic;
using UnityEngine;

public class CarWaypoints : MonoBehaviour
{
    [SerializeField] private float _waypointReachedDistance = 0.5f;
    [SerializeField] private Transform _targetMarker;

    private List<Waypoint> _allWaypoints;
    private Waypoint _currentWaypoint;
    private Vector2 _weightedCarTargetPosition;

    public int Count => _allWaypoints.Count;
    public float NormalizedProgress => CurrentWaypoint.Index / (float)Count;
    public Waypoint CurrentWaypoint => _currentWaypoint;
    public Vector2 WeightedCurrentPostion => _weightedCarTargetPosition;
    public event Action WaypointAdvanced;

    public void Initialise(List<Waypoint> waypoints)
    {
        _allWaypoints = waypoints;
        _currentWaypoint = waypoints[0];
        SetWeightedCarTargetPosition(0f);
        UpdateMarker();
        //Debug.Log($"CarWaypoints Initialise Complete {_currentWaypoint}");

        WaypointAdvanced?.Invoke();
    }

    public void SetWeightedCarTargetPosition(float weight)
    {
        _weightedCarTargetPosition = CurrentWaypoint.GetTargetPosition(weight);
    }

    public void SnapToNearestWaypoint()
    {
        _currentWaypoint = FindNearestWaypoint(transform.position);
        SetWeightedCarTargetPosition(0f);
        WaypointAdvanced?.Invoke();
    }

    private Waypoint FindNearestWaypoint(Vector2 pos)
    {
        Waypoint best = null;
        float bestDist = float.MaxValue;

        foreach (var wp in _allWaypoints)
        {
            Vector2 toWp = wp.Position - pos;
            if(Vector2.Dot(toWp.normalized, transform.right) < 0f) continue;
            float len = toWp.magnitude;
            if(len < bestDist)
            {
                bestDist = len;
                best = wp;
            }
        }

        return best;
    }

    private void UpdateMarker()
    {
        if(_targetMarker) _targetMarker.position = _weightedCarTargetPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (_currentWaypoint?.Next == null) return;

        float distance = Vector2.Distance(transform.position, _weightedCarTargetPosition);
        if(distance < _waypointReachedDistance)
        {
            _currentWaypoint = _currentWaypoint.Next;
            SetWeightedCarTargetPosition(0f);
            WaypointAdvanced?.Invoke();
        } 
        UpdateMarker();
    }
}
