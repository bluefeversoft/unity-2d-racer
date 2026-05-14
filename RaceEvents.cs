using System;

public static class RaceEvents
{
    public static event Action RaceStart;

    public static void EmitRaceStart() => RaceStart?.Invoke();
}
