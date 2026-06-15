using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class RaceController : MonoBehaviour
{
    [SerializeField] private int _totalLaps = 3;
    [SerializeField] private float _graceTime = 5.0f;

    private Dictionary<CarCore, CarRaceData> _raceData = new();    
    private bool _started = false;
    private bool _finished = false;
    private bool _graceTimerRunning = false;
    private float _raceTime = 0.0f;
    private float _finishDeadline = 0.0f;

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

        if(_graceTimerRunning && _raceTime > _finishDeadline)
        {
            FinishRace();
        }
    }

    private void OnRaceStart()
    {
        _started = true;
    }

    private bool AllCarsFinished()
    {
        foreach (var data in _raceData.Values)
        {
            if(!data.RaceCompleted) return false;
        }
        return true;
    }

    private void FinishRace()
    {
        _finished = true;

        Debug.Log($"Race finished at race time {_raceTime:0.00}s");

        foreach (var (car, data) in _raceData)
        {
            car.SetRaceOver();

            if(data.RaceCompleted) continue;

            data.ForceFinish(_raceTime, car.NormalizedProgress);
            Debug.Log($"Race DNF {car.CarName} {car.NormalizedProgress:0.00} {data.TotalProgress:0.00}");
        }

        var standings =  new List<CarRaceData>(_raceData.Values);
        standings.Sort((a, b) =>
        {
            int compareLaps = b.CompletedLaps.CompareTo(a.CompletedLaps);
            if(compareLaps != 0) return compareLaps;

            if(a.RaceCompleted && b.RaceCompleted)
                return a.TotalTime.CompareTo(b.TotalTime);
            
            return b.TotalProgress.CompareTo(a.TotalProgress);
        });

        RaceEvents.EmitRaceOver(standings);
    }


    private void OnLapCompleted(CarCore car, float lapTime, int laps)
    {
        if(!_started || _finished) return;
        if(!_raceData.TryGetValue(car, out var data)) return;

        data.AddLapTime(lapTime);
    
        if(data.RaceCompleted)
        {
            car.SetRaceOver();
            data.SetTotalTime(_raceTime);
            string log = $"[RaceController] {data.CarName} Finished!";
            log += $" best:{data.BestLap:0.00}s total time:{data.TotalTime:0.00}s";
            Debug.Log(log);

            if(AllCarsFinished())
            {
                FinishRace();
                return;
            }

            if(!_graceTimerRunning)
            {
                _graceTimerRunning = true;
                _finishDeadline = _raceTime + _graceTime;
                Debug.Log($"Started grace time at race time:{_raceTime:0.00}s deadline:{_finishDeadline:0.00}s");
            }
        }
    }
}
