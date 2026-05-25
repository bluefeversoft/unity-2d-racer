using UnityEngine;

[RequireComponent(typeof(CarCore))]
public class CarLapCounter : MonoBehaviour
{
    private int _completedLaps = 0;
    private int _totalVerifications;
    private int _nextExpectedVerification = 0;
    private float _lapTime = 0f;
    private bool _lapStarted;
    private CarCore _core;

    private void Awake()
    {
        _core = GetComponent<CarCore>();
    }

    private void Start()
    {
        var verifications = FindObjectsByType<Verification>(FindObjectsSortMode.None);
        foreach (var var in verifications)
        {
            if(!var.IsStartFinish)
                _totalVerifications++;
        }
        //Debug.Log($"{name} totalVerifications {_totalVerifications}");
    }

    private void Update()
    {
        _lapTime += Time.deltaTime;
    }

    public void OnVerificationPassed(int index)
    {
        if(index != _nextExpectedVerification)
        {
            //Debug.Log($"{name} ignored verification {index} (expected {_nextExpectedVerification})");
            return;
        }

        //Debug.Log($"{name} accepted verification {index}");
        _nextExpectedVerification++;
    }

    public void OnStartFinishCrossed()
    {
        if(!_lapStarted)
        {
            _lapStarted = true;
            _lapTime = 0.0f;
            return;
        }
        if(_nextExpectedVerification >= _totalVerifications)
        {
            CompleteLap();
        }
        ResetForNextLap();
    }

    private void CompleteLap()
    {
        _completedLaps++;
        Debug.Log($"{name} CompleteLap: {_completedLaps} lapTime={_lapTime:F2}");
        RaceEvents.EmitLapCompleted(_core, _lapTime, _completedLaps);
        _lapTime = 0.0f;
    }

    private void ResetForNextLap()
    {
        _nextExpectedVerification = 0;
    }
}
