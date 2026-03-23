using UnityEngine;

public class Track : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("OnTriggerEnter2D");
        var bounce = other.GetComponent<CarBounce>();
        if (bounce == null) return;

        bounce.HitBoundary();
    }
}
