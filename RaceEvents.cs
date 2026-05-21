using System;

public static class RaceEvents
{
    public static event Action RaceStart;
    public static event Action<CarCore, float> LapCompleted;

    public static void EmitRaceStart() => RaceStart?.Invoke();
    public static void EmitLapCompleted(CarCore car,  float lapTime) 
        => LapCompleted?.Invoke(car, lapTime);
}
