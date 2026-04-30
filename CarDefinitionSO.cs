using UnityEngine;

[CreateAssetMenu(fileName = "CarDefinitionSO", menuName = "Scriptable Objects/CarDefinitionSO")]
public class CarDefinitionSO : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string _carName;
    [SerializeField] private int _carNumber;

    [Header("Visuals")]
    [SerializeField] private Sprite _carSprite;

    public Sprite CarSprite => _carSprite;
    public string CarName => _carName;
    public int CarNumber => _carNumber;

    public override string ToString()
    {
        return $"#{_carNumber} {_carName}";
    }
}
