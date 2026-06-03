using UnityEngine;

public class CarRaceData
{
    public const float DefaultLapTime = 999.99f;

    public string CarName { get; private set;}
    public int CompletedLaps { get; private set;} = 0;
    public float BestLap { get; private set;} = DefaultLapTime;
    public float TotalTime { get; private set;} = DefaultLapTime;
    public bool RaceCompleted => CompletedLaps >= _targetLaps;

    private int _targetLaps;

    public CarRaceData(CarCore car, int targetLaps)
    {
        CarName = car.CarName;
        _targetLaps = targetLaps;
    }

    public void AddLapTime(float lapTime)
    {
        CompletedLaps++;
        BestLap = Mathf.Min(BestLap, lapTime);
    }

    public void SetTotalTime(float totalTime)
    {
        TotalTime = totalTime;
    }
}
