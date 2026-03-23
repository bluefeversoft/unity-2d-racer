using UnityEngine;

public class CarCore : MonoBehaviour
{
    [SerializeField] private CarDefinitionSO _carDefinition;
    [SerializeField] private SpriteRenderer _carSpriteRenderer;

    private void Awake()
    {
        if (_carDefinition == null)
        {
            Debug.LogError("CarDefinitionSO missing", this);
            enabled = false;
            return;
        }

        if (_carSpriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer missing", this);
            enabled = false;
            return;
        }

        _carSpriteRenderer.sprite = _carDefinition.CarSprite;
        Debug.Log($"Car ready: {_carDefinition}");
    }
}
