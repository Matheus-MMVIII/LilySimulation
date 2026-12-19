using System.Numerics;

namespace LilySimulation.Plant;

public class Flower
{
    public Vector3 Position { get; set; }

    public List<Petal> Petals { get; set; } = new();

    public float OpeningProgress { get; set; } // 0f -> 1f

    public void CreatePetals(Vector3[] Directions)
    {
        for (int i = 0; i < 4; i++)
        {
            Petal petal = new Petal
            {
                Position = Position,
                Direction = Directions[i],
                Length = 4f,
                Width = 3f
            };

            Petals.Add(petal);
        }
    }
}