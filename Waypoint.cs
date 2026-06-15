using UnityEngine;

public class Waypoint
{
    public Vector2 Position { get; private set; }
    public int Index { get; private set; }

    public Waypoint Next { get; private set; }
    public Waypoint Prev { get; private set; }
    public float RadiusFactor { get; private set; }
   
    private Vector2 _leftDir;
    private Vector2 _rightDir;
    private float _leftClearance;
    private float _rightClearance;
    private float _turnRadius;


    public Waypoint(Vector2 position, int index)
    {
        Position = position;
        Index = index;
    }

    public void Initialise(
        float radiusFactor, float turnRadius,
        Vector2 leftDir,  Vector2 rightDir, 
        float leftClearance, float rightClearance)
    {
        _leftDir       = leftDir;
        _rightDir      = rightDir;
        _leftClearance  = leftClearance;
        _rightClearance = rightClearance;
        RadiusFactor  = radiusFactor;
        _turnRadius = turnRadius;
    }

    public void Connect(Waypoint prev, Waypoint next)
    {
        Prev = prev;
        Next = next;
    }

    public Vector2 GetTargetPosition(float weight)
    {
        if(Mathf.Approximately(weight, 0f)) return Position;

        float amount = Mathf.Abs(weight);

        return weight > 0f 
        ? Position + _rightDir * ( amount * _rightClearance)
        : Position + _leftDir * ( amount * _leftClearance);
    }
    
    public override string ToString()
    {
        return $"Waypoint(idx={Index} pos={Position} left={_leftClearance:F2} right={_rightClearance:F2} turnRadius={_turnRadius:F2} radiusFactor={RadiusFactor:F2})";
    }

    public void DrawGizmos()
    {
        Gizmos.color = Color.Lerp(Color.green, Color.red, RadiusFactor);
        Gizmos.DrawSphere(Position, 0.15f);

        Gizmos.color = Color.white;
        Gizmos.DrawLine(Position, Next.Position);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(Position, Position + _leftDir * _leftClearance);

        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(Position, Position + _rightDir * _rightClearance);
    }
}
