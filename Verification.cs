using UnityEngine;

public class Verification : MonoBehaviour
{
    [SerializeField] private int _index = -1;
    [SerializeField] private bool _isStartFinish = false;

    public bool IsStartFinish => _isStartFinish;

    private void OnTriggerEnter2D(Collider2D other)
    {
        CarLapCounter car = other.GetComponent<CarLapCounter>();
        if(car == null) return;

        if(_isStartFinish)
            car.OnStartFinishCrossed();
        else
            car.OnVerificationPassed(_index);
    }
}
