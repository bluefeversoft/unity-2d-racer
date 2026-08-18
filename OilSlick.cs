using System.Collections;
using UnityEngine;

public class OilSlick : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        var carSlip = other.GetComponent<CarSlip>();
        if (carSlip == null) return;
        carSlip.HitOil();
    }
}
