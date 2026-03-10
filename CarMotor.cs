using UnityEngine;

public class CarMotor : MonoBehaviour
{
    public float Velocity { get; set; } = 3f;

    public void MoveForward(float dt)
    {
        transform.position += transform.right * Velocity * dt;
    }

    private void FixedUpdate()
    {
        MoveForward(Time.fixedDeltaTime);
    }
}
