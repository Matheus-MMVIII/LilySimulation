using System.Numerics;
using LilySimulation.Plant;

namespace LilySimulation.Simulation;

public class PlantSimulation
{
    private Lily? _lily;
    public Lily CreateLily()
    {
        int seed = Random.Shared.Next();
        Console.WriteLine("seed: "+ seed);

        Random random = new Random(seed);

        return _lily = new(Vector3.Zero, random.Next());
    }

    public void Update(float deltaTime)
    {
        _lily.Age += deltaTime;

        _lily.Update();
    }
}