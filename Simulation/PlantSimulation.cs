using LilySimulation.Plant;

namespace LilySimulation.Simulation;

public class PlantSimulation
{
    private static Lily? _lily;
    public static Lily CreateLily()
    {
        int seed = Random.Shared.Next();
        Console.WriteLine("seed: "+ seed);

        Random random = new Random(seed);

        return _lily = new(random.Next());
    }

    public static void Update(float deltaTime)
    {
        _lily.Age += deltaTime;

        _lily.Update();
    }
}