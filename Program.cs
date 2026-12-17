
using System;
using System.Numerics;
using Raylib_cs;
using LilySimulation.Rendering;
using LilySimulation.Voxels;

namespace LilySimulation;

internal static class Program
{
    private const int ScreenWidth = 1280;
    private const int ScreenHeight = 720;

    private static Vector3 cubePosition = new(0.5f, 0.5f, 0.5f);

    [STAThread]
    private static void Main()
    {
        Renderer3D.InicializeWindow(ScreenWidth, ScreenHeight, "Lily Simulation");

        var voxels = new List<Voxel>
        {
            new Voxel { Position = new(0.5f, 0.5f, 0.5f), Color = Color.Brown, Type = VoxelType.Center },
            new Voxel { Position = new(0.5f, 1.5f, 0.5f), Color = Color.Brown, Type = VoxelType.Center }
        };

        Renderer3D.Draw(voxels);
    }
}
