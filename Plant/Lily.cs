using System.Numerics;

namespace LilySimulation.Plant;

public class Lily
{
    public Vector3 Position { get; set; }
    public int Seed { get; }

    public float Age { get; set; }

    public Stem Stem { get; set; }

    public List<Leaf> Leaves { get; set; } = new();

    public Flower? Flower { get; set; }

    private static Vector3[] Directions =
    {
        new Vector3(1, 0, 0),
        new Vector3(0, 0, 1),
        new Vector3(-1, 0, 0),
        new Vector3(0, 0, -1)
    };

    public Lily(int seed)
    {
        Seed = seed;

        Stem = new Stem{
            Height = 0f,
            Thickness = 1f
        };
    }

    public void Update()
    {
        switch (Age)
        {
            case < 10:
                Stem.Height += 0.1f;
                break;
            case < 20:
                Stem.Height += 0.1f;
                if (Leaves.Count < 4)
                {
                    var l = new Leaf
                    {
                        Position = Position + new Vector3(0, Stem.Height, 0f),
                        Direction = Directions[Leaves.Count],
                        Length = 2f,
                        Width = 1f
                    };
                    Leaves.Add(l);
                }

                foreach (Leaf leaf in Leaves)
                {
                    leaf.Length += 0.1f;
                }
                break;
            case < 40:
                if (Flower == null)
                {
                    Flower = new Flower
                    {
                        Position = new Vector3(Position.X, Position.Y + Stem.Height, Position.Z),
                        OpeningProgress = 0f
                    };

                    Flower.CreatePetals(Directions);
                }
                else
                {
                    Flower.OpeningProgress += 0.1f;
                }
                break;
            default:
                break;
        }
    }
}