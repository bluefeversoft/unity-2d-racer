using System.Collections;
using UnityEngine;

public class OilSlick : MonoBehaviour
{
    [SerializeField] private float _lifeTime = 10f;

    private void Start()
    {
        StartCoroutine(LifeRoutine());
    }

    private IEnumerator LifeRoutine()
    {
        yield return new WaitForSeconds(_lifeTime);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var carSlip = other.GetComponent<CarSlip>();
        if (carSlip == null) return;
        carSlip.HitOil();
    }
}
