using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class RaceController : MonoBehaviour
{
    [SerializeField] private int _totalLaps = 3;

    private Dictionary<CarCore, CarRaceData> _raceData = new();    
    private bool _started;
    private bool _finished;
    private float _raceTime;

    void Awake()
    {
        var cars = FindObjectsByType<CarCore>(FindObjectsSortMode.None);
        foreach (var car in cars)
        {
            _raceData[car] = new CarRaceData(car, _totalLaps);
        }
        Debug.Log($"RaceController cars:{_raceData.Count} laps: {_totalLaps}");
    }

    private void OnEnable()
    {
        RaceEvents.LapCompleted += OnLapCompleted;
        RaceEvents.RaceStart += OnRaceStart;
    }

    private void OnDisable()
    {
        RaceEvents.LapCompleted -= OnLapCompleted;
        RaceEvents.RaceStart -= OnRaceStart;
    }

    private void Update()
    {
        if(!_started || _finished) return;
        _raceTime += Time.deltaTime;
    }

    private void OnRaceStart()
    {
        _started = true;
    }

    private void FinishRace(CarRaceData data)
    {
        _finished = true;
        data.SetTotalTime(_raceTime);
        string log = $"[RaceController] Race over! Winner is: {data.CarName} in {data.TotalTime:0.00}s";
        log += $" best:{data.BestLap:0.00}s";
        Debug.Log(log);
        var standings =  new List<CarRaceData>(_raceData.Values);

        standings.Sort((a, b) =>
        {
            int compareLaps = b.CompletedLaps.CompareTo(a.CompletedLaps);
            if(compareLaps != 0) return compareLaps;
            return a.TotalTime.CompareTo(b.TotalTime);
        });

        RaceEvents.EmitRaceOver(standings);
    }


    private void OnLapCompleted(CarCore car, float lapTime, int laps)
    {
        if(!_started || _finished) return;
        if(!_raceData.TryGetValue(car, out var data)) return;

        data.AddLapTime(lapTime);

        string log = $"[RaceController] {data.CarName} lap: {data.CompletedLaps} / {_totalLaps}";
        log += $" best:{data.BestLap:0.00}s";
        Debug.Log(log);
    
        if(data.RaceCompleted)
        {
            FinishRace(data);
        }
    }
}
