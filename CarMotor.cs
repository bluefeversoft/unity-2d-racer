using UnityEngine;

public class CarMotor : MonoBehaviour
{
    public float Velocity { get; set; }

    public void MoveForward(float dt)
    {
        transform.position += transform.right * Velocity * dt;
    }
}
