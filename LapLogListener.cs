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

    private void OnLapCompleted(CarCore car, float lapTime)
    {
        Debug.Log($"[LapLog] {car.name} lap: {lapTime:F2}");
    }
}
