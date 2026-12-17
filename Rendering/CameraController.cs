
using System;
using System.Numerics;
using Raylib_cs;

namespace LilySimulation.Rendering;

public class CameraController
{

    private static float yaw = MathF.PI / 4f;
    private static float pitch = MathF.PI / 6f;

    private static float distance = 8f;

    public static void UpdateCameraOrbit()
    {
        if (Raylib.IsMouseButtonDown(MouseButton.Left))
        {
            Vector2 mouseDelta = Raylib.GetMouseDelta();

            yaw -= mouseDelta.X * 0.01f;
            pitch -= mouseDelta.Y * 0.01f;

            pitch = Math.Clamp(pitch, 0.1f, 1.45f);
        }

        float wheel = Raylib.GetMouseWheelMove();

        distance -= wheel * 0.7f;

        distance = Math.Clamp(distance, 3f, 20f);
    }

    public static Camera3D CreateCamera()
    {
        Vector3 target = Vector3.Zero;

        float horizontalDistance = distance * MathF.Cos(pitch);

        Vector3 position = new(
            target.X + horizontalDistance * MathF.Sin(yaw),
            target.Y + distance * MathF.Sin(pitch),
            target.Z + horizontalDistance * MathF.Cos(yaw)
        );

        return new Camera3D
        {
            Position = position,
            Target = target,
            Up = Vector3.UnitY,
            FovY = 45f,
            Projection = CameraProjection.Perspective
        };
    }
}