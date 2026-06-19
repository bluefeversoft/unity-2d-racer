using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour, 
        GameInputActions.ICarActions, GameInputActions.IUiCountDownActions
{
    public static GameInput Instance { get; private set; }

    private GameInputActions _actions;

    public event Action<float> ThrottleChanged;
    public event Action<float> SteeringChanged;
    public event Action StartRacePressed;
    public event Action TestPressed;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _actions = new GameInputActions();
        _actions.Car.SetCallbacks(this);
        _actions.UiCountDown.SetCallbacks(this);
    }

    private void OnEnable()
    {
        _actions.Enable();
    }

    private void OnDisable()
    {
        _actions.Disable();
    }

    public void OnThrottle(InputAction.CallbackContext context)
    {
        //Debug.Log($"Throttle: {context.ReadValue<float>()}");
        ThrottleChanged?.Invoke(context.ReadValue<float>());
    }

    public void OnSteering(InputAction.CallbackContext context)
    {
        //Debug.Log($"Steering: {context.ReadValue<float>()}");
        SteeringChanged?.Invoke(context.ReadValue<float>());
    }

    public void OnStartRace(InputAction.CallbackContext context)
    {
        if(context.started) StartRacePressed?.Invoke();
    }

    public void OnTest(InputAction.CallbackContext context)
    {
        if(context.started) TestPressed?.Invoke();
    }
}
