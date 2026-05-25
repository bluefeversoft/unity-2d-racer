using System;
using UnityEngine;

public class LapLogListener : MonoBehaviour
{
    private void OnEnable()
    {
        RaceEvents.LapCompleted += OnLapCompleted;
    }

    private void OnDisable()
    {
        RaceEvents.LapCompleted -= OnLapCompleted;
    }

    private void OnLapCompleted(CarCore car, float lapTime, int laps)
    {
        Debug.Log($"[LapLog] {car.name} lapTime: {lapTime:F2} laps: {laps}");
    }
}
