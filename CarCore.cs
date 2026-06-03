using System;
using System.Collections.Generic;
using UnityEngine;


public enum CarState
{
    Waiting,
    Driving,
    Bouncing
}


public class CarCore : MonoBehaviour
{
    [SerializeField] private CarDefinitionSO _carDefinition;
    [SerializeField] private SpriteRenderer _carSpriteRenderer;

    public CarState State { get; private set; } = CarState.Waiting;
    public event Action BounceEnded;

    public string CarName => _carDefinition.CarName;
    public Sprite CarSprite => _carDefinition.CarSprite;

    private void Awake()
    {
        if (_carDefinition == null)
        {
            Debug.LogError("CarDefinitionSO missing from scene");
            enabled = false;
            return;
        }
        if (_carSpriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer missing from scene");
            enabled = false;
            return;
        }
        _carSpriteRenderer.sprite = _carDefinition.CarSprite;
        Debug.Log($"Car ready: {_carDefinition}");
    }

    private void OnEnable()
    {
        RaceEvents.RaceStart += OnRaceStart;
        RaceEvents.RaceOver += OnRaceOver;
    }

    private void OnRaceStart()
    {
        ChangeState(CarState.Driving);
    }

    private void OnDisable()
    {
        RaceEvents.RaceStart -= OnRaceStart;
        RaceEvents.RaceOver -= OnRaceOver;
    }

    private void OnRaceOver(List<CarRaceData> _)
    {
        ChangeState(CarState.Waiting);
    }

    public void ChangeState(CarState newState)
    {
        if (State == newState) return;

        Debug.Log($"CarCore ChangeState: {newState}");

        bool leavingBounce = State == CarState.Bouncing;
        State = newState;

        if(leavingBounce) BounceEnded?.Invoke();

    }
}
