using UnityEngine;

public class Waypoint
{
    public Vector2 Position { get; private set; }
    public Waypoint Next => _next;

    private Waypoint _next;    

    public Waypoint(Vector2 position)
    {
        Position = position;
    }

    public void SetNext(Waypoint wp)
    {
        _next = wp;
    }
    
    public override string ToString()
    {
        return $"Waypoint(pos={Position})";
    }
}
