using LilySimulation.Voxels;
using Raylib_cs;

namespace LilySimulation.Rendering;

public class Renderer3D
{
    private static readonly float s_cubeSize = 1f;

    public static void InicializeWindow(int screenWidth, int screenHeight, string name)
    {
        Raylib.InitWindow(
            screenWidth,
            screenHeight,
            name
        );

        Raylib.SetTargetFPS(60);
    }

    public static void Draw(List<Voxel> voxels)
    {
        Camera3D camera = CameraController.CreateCamera();
        CameraController.UpdateCameraOrbit();

        Raylib.BeginDrawing();

        Raylib.ClearBackground(Color.RayWhite);

        Raylib.BeginMode3D(camera);

        Raylib.DrawGrid(64, s_cubeSize);

        foreach (var voxel in voxels)
        {
            Raylib.DrawCube(
                voxel.Position,
                s_cubeSize, s_cubeSize, s_cubeSize,
                voxel.Color
            );

            Raylib.DrawCubeWires(
                voxel.Position,
                s_cubeSize, s_cubeSize, s_cubeSize,
                Color.Black
            );
        }
        
        Raylib.EndMode3D();

        Raylib.DrawFPS(20, 10);

        Raylib.EndDrawing();
    }

    public static void CloseWindow()
    {
        Raylib.CloseWindow();
    }
}