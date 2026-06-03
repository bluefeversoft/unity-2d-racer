using System;
using System.Collections.Generic;

public static class RaceEvents
{
    public static event Action RaceStart;
    public static event Action<List<CarRaceData>> RaceOver;
    public static event Action<CarCore, float, int> LapCompleted;

    public static void EmitRaceStart() => RaceStart?.Invoke();
    public static void EmitRaceOver(List<CarRaceData> standings) => RaceOver?.Invoke(standings);
    public static void EmitLapCompleted(CarCore car, float lapTime, int laps) 
        => LapCompleted?.Invoke(car, lapTime, laps);
}
