using System.Numerics;

namespace LilySimulation.Plant;

public class Leaf
{
    public Vector3 Position { get; set; }

    public Vector3 Direction { get; set; }

    public float Length { get; set; }

    public float Width { get; set; }

    public float GrowthProgress { get; set; }

    public float Angle { get; set; }
}