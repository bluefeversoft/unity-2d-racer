using UnityEngine;

public class CarUIManager : MonoBehaviour
{
    [SerializeField] private CarUi[] _uiSlots;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var cars = FindObjectsByType<CarCore>(FindObjectsSortMode.None);

        for (int i = 0; i < _uiSlots.Length; i++)
        {
            if(i < cars.Length)
            {
                _uiSlots[i].InitCarDetails(cars[i]);
                _uiSlots[i].gameObject.SetActive(true);
            }
        }
    }
}
