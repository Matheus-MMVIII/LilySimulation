namespace LilySimulation.Plant;

public class Lily
{
    public int Seed { get; }

    public float Age { get; set; }

    public Stem Stem { get; set; }

    public List<Leaf> Leaves { get; set; } = new();

    public Flower? Flower { get; set; }

    public Lily(int seed)
    {
        Seed = seed;

        Stem = new Stem();
    }
}