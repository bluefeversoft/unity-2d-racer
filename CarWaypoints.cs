using System;
using System.Collections.Generic;
using UnityEngine;

public class CarWaypoints : MonoBehaviour
{
    [SerializeField] private float _waypointReachedDistance = 0.5f;
    [SerializeField] private Transform _targetMarker;

    private List<Waypoint> _allWaypoints;
    private Waypoint _currentWaypoint;

    public Waypoint CurrentWaypoint => _currentWaypoint;
    public event Action OnWaypointAdvanced;

    public void Initialise(List<Waypoint> waypoints)
    {
        _allWaypoints = waypoints;
        _currentWaypoint = waypoints[0];
        UpdateMarker();
        Debug.Log($"CarWaypoints Initialise Complete {_currentWaypoint}");

        OnWaypointAdvanced?.Invoke();
    }

    private void UpdateMarker()
    {
        if(_targetMarker) _targetMarker.position = _currentWaypoint.Position;
    }

    // Update is called once per frame
    void Update()
    {
        if (_currentWaypoint?.Next == null) return;

        float distance = Vector2.Distance(transform.position, _currentWaypoint.Position);
        if(distance < _waypointReachedDistance)
        {
            _currentWaypoint = _currentWaypoint.Next;
            OnWaypointAdvanced?.Invoke();
        } 
        UpdateMarker();
    }
}
