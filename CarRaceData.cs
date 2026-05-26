using UnityEngine;

public class CarRaceData
{
    public string CarName { get; private set;}
    public int CompletedLaps { get; private set;} = 0;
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
    }
}
