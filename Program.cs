
using System;
using System.Numerics;
using Raylib_cs;
using LilySimulation.Rendering;

namespace LilySimulation;

internal static class Program
{
    private const int ScreenWidth = 1280;
    private const int ScreenHeight = 720;

    private static Vector3 cubePosition = new(0.5f, 0.5f, 0.5f);

    [STAThread]
    private static void Main()
    {
        Raylib.InitWindow(
            ScreenWidth,
            ScreenHeight,
            "Lily Simulation"
        );

        Raylib.SetTargetFPS(60);


        while (!Raylib.WindowShouldClose())
        {
            Camera3D camera = CameraController.CreateCamera();
            CameraController.UpdateCameraOrbit();


            Raylib.BeginDrawing();

            Raylib.ClearBackground(Color.RayWhite);

            Raylib.BeginMode3D(camera);

            Raylib.DrawGrid(32, 1f);


            Raylib.DrawCube(
                cubePosition,
                1f, 1f, 1f,
                Color.SkyBlue
            );

            Raylib.DrawCubeWires(
                cubePosition,
                1f, 1f, 1f,
                Color.DarkBlue
            );

            Raylib.EndMode3D();

            Raylib.DrawFPS(20, 10);

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}
