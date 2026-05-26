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
        Debug.Log($"[RaceController] Race over! Winner is: {data.CarName} in {_raceTime:0.00}s");
        RaceEvents.EmitRaceOver();
    }


    private void OnLapCompleted(CarCore car, float lapTime, int laps)
    {
        if(!_started || _finished) return;
        if(!_raceData.TryGetValue(car, out var data)) return;

        data.AddLapTime(lapTime);

        Debug.Log($"[RaceController] {data.CarName} lap: {data.CompletedLaps} / {_totalLaps}");
    
        if(data.RaceCompleted)
        {
            FinishRace(data);
        }
    }
}
