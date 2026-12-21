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

    public Lily(Vector3 position, int seed)
    {
        Seed = seed;

        Position = position;

        Stem = new Stem{
            Height = 0f,
            Thickness = 1f
        };
    }

    public void Update()
    {
        Console.WriteLine("Age: "+Age);
        switch (Age)
        {
            case < 15:
                Stem.Height += 0.05f;
                break;
            case < 30:
                Stem.Height += 0.01f;
                if (Leaves.Count < 4)
                {
                    var l = new Leaf
                    {
                        Position = Position + new Vector3(0, Stem.Height, 0f),
                        Direction = Directions[Leaves.Count],
                        Heigth = 2f,
                        Width = 1f
                    };
                    Leaves.Add(l);
                }

                foreach (Leaf leaf in Leaves)
                {
                    if (leaf.Heigth < 7)
                        leaf.Heigth += 0.01f;

                    if (leaf.Width < 3)
                        leaf.Width += 0.005f;
                }
                break;
            case < 100:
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
        Age += 0.05f;
    }
}