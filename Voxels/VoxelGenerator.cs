using System.Numerics;
using Raylib_cs;
using LilySimulation.Plant;
using System.Diagnostics;

namespace LilySimulation.Voxels;

public class VoxelGenerator
{
    public static List<Voxel> GenerateVoxels(Lily lily)
    {
        List<Voxel> voxels = new();

        Vector3 initialPos = lily.Position;

        for (int i = 0; i < lily.Stem.Height; i++)
        {
            voxels.Add(new Voxel
            {
                Position = new Vector3(initialPos.X, initialPos.Y + i, initialPos.Z),
                Color = Color.Brown,
                Type = VoxelType.Stem
            });
        }

        foreach (Leaf leaf in lily.Leaves)
        {
            GenerateLeaf(leaf, voxels);
        }

        if (lily.Flower != null)
        {
            voxels.Add(new Voxel
            {
                Position = lily.Flower.Position,
                Color = Color.Yellow,
                Type = VoxelType.Flower
            });

            foreach (Petal petal in lily.Flower.Petals)
            {
                voxels.Add(new Voxel
                {
                    Position = Vector3.Add(petal.Position, petal.Direction),
                    Color = Color.Pink,
                    Type = VoxelType.Petal
                });
            }
        }

        return VoxelGrid.RoundVoxels(voxels);
    }

    private static void GenerateLeaf(Leaf leaf, List<Voxel> voxels)
    {
        int length = Math.Max(1, (int)MathF.Ceiling(leaf.Heigth));

        int maxWidth = Math.Max(1, (int)MathF.Round(leaf.Width));

        Vector3 direction = Vector3.Normalize(
            new Vector3(
                leaf.Direction.X,
                0,
                leaf.Direction.Z
            )
        );

        Vector3 side = new Vector3(
            -direction.Z,
            0,
            direction.X
        );

        for (int i = 0; i < length; i++)
        {
            float t = i / (float)Math.Max(1, length - 1);

            float widthProgress = MathF.Sin(MathF.PI * t);

            int currentWidth = Math.Max(
                1,
                (int)MathF.Round(
                    1 + (maxWidth - 1) * widthProgress
                )
            );

            float verticalOffset =
                1.25f * MathF.Sin(MathF.PI * t)
                - 2f * t * t;

            int start = -(currentWidth / 2);

            for (int j = 0; j < currentWidth; j++)
            {
                int lateralOffset = start + j;

                Vector3 position =
                    leaf.Position
                    + direction * i
                    + side * lateralOffset
                    + leaf.Direction
                    + new Vector3(0, verticalOffset, 0);

                voxels.Add(new Voxel
                {
                    Position = position,
                    Color = Color.Green,
                    Type = VoxelType.Leaf
                });
            }
        }
    }
}