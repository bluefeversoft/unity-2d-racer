using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LeaderBoard : MonoBehaviour
{
    [SerializeField] private GameObject _leaderBoardPanel;
    [SerializeField] private TextMeshProUGUI _label;
    [SerializeField] private int _pos1 = 400;
    [SerializeField] private int _pos2 = 650;
    [SerializeField] private int _pos3 = 900;

    private void OnEnable()
    {
        RaceEvents.RaceOver += OnRaceOver;
    }

    private void OnDisable()
    {
        RaceEvents.RaceOver -= OnRaceOver;
    }

    private void OnRaceOver(List<CarRaceData> standings)
    {
        string text = $"Car<pos={_pos1}>Time<pos={_pos2}>Best<pos={_pos3}>Laps";
        foreach (var d in standings)
        {
            string timeText = d.RaceCompleted ? $"{d.TotalTime:0.00}s": "DNF";
            text += "\n" + d.CarName +
                    $"<pos={_pos1}>{timeText}" +
                    $"<pos={_pos2}>{d.BestLap:0.00}s" +
                    $"<pos={_pos3}>{d.CompletedLaps:D2}";
        }
        _label.text = text;
        _leaderBoardPanel.SetActive(true);
    }
}
