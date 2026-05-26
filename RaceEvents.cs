using System;

public static class RaceEvents
{
    public static event Action RaceStart;
    public static event Action RaceOver;
    public static event Action<CarCore, float, int> LapCompleted;

    public static void EmitRaceStart() => RaceStart?.Invoke();
    public static void EmitRaceOver() => RaceOver?.Invoke();
    public static void EmitLapCompleted(CarCore car, float lapTime, int laps) 
        => LapCompleted?.Invoke(car, lapTime, laps);
}
