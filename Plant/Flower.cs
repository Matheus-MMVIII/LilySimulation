using System.Numerics;

namespace LilySimulation.Plant;

public class Flower
{
    public Vector3 Position { get; set; }

    public Vector3 Direction { get; set; }

    public List<Petal> Petals { get; set; } = new();

    public float OpeningProgress { get; set; }
}