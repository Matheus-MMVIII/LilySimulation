using LilySimulation.Core;

namespace LilySimulation;

internal static class Program
{

    [STAThread]
    private static void Main()
    {
        SimulationManager.Run();
    }
}
