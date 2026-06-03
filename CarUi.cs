using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class CarUi : MonoBehaviour
{
    [SerializeField] private Image _carImage;
    [SerializeField] private TextMeshProUGUI _carNameLabel;
    [SerializeField] private TextMeshProUGUI _lapLabel;
    [SerializeField] private TextMeshProUGUI _lapTimeLabel;

    private CarCore _car;

    private void OnEnable()
    {
        RaceEvents.LapCompleted += OnLapCompleted;
    }

    private void OnDisable()
    {
        RaceEvents.LapCompleted -= OnLapCompleted;
    }

    private void UpdateLabels(float lapTime, int laps)
    {
        _lapTimeLabel.text = $"Last: {lapTime:0.00}s";
        _lapLabel.text = $"Lap: {laps + 1:D2}";
    }

    private void OnLapCompleted(CarCore car, float lapTime, int laps)
    {
        if(car != _car) return;
        UpdateLabels(lapTime, laps);
    }

    public void InitCarDetails(CarCore car)
    {
        _car = car;
        _carNameLabel.text = _car.CarName;
        _carImage.sprite = _car.CarSprite;
        UpdateLabels(0f, 0);
    }

}
