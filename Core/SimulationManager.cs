using System;
using System.Numerics;
using Raylib_cs;
using LilySimulation.Rendering;
using LilySimulation.Voxels;
using LilySimulation.Plant;
using LilySimulation.Simulation;

namespace LilySimulation.Core;

public class SimulationManager
{
    
    private const int ScreenWidth = 1280;
    private const int ScreenHeight = 720;

    public static void Run()
    {
        Renderer3D.InicializeWindow(ScreenWidth, ScreenHeight, "Lily Simulation");

        PlantSimulation plantSimulation = new();

        Lily lily = plantSimulation.CreateLily();

        while (!Raylib.WindowShouldClose())
        {
            lily.Update();

            List<Voxel> voxels = VoxelGenerator.GenerateVoxels(lily);

            Renderer3D.Draw(voxels);
        
        }
        Renderer3D.CloseWindow();

    }
}