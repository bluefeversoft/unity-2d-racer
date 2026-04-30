using UnityEngine;

public class Track : MonoBehaviour
{ 
    private Collider2D[] _walls;

    private void Awake()
    {
        _walls = GetComponents<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var bounce = other.GetComponent<CarBounce>();
        if (bounce == null) return;

        Vector2 carPosition = other.transform.position;
        Vector2 nearestPoint = carPosition;
        float nearestDist = float.MaxValue;

        foreach (var wall in _walls)
        {
            Vector2 checkPoint = wall.ClosestPoint(carPosition);
            float distance = Vector2.Distance(carPosition, checkPoint);
            if (distance < nearestDist)
            {
                nearestDist = distance;
                nearestPoint = checkPoint;
            }
        }
        Vector2 dir = (carPosition - nearestPoint).normalized;
        //Debug.DrawLine(carPosition, carPosition + dir, Color.red, 2.0f);
        //Debug.Log("OnTriggerEnter2D");
        bounce.HitBoundary(dir);
    }
}
