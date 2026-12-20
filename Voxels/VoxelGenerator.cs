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
            voxels.Add(new Voxel
            {
                Position = Vector3.Add(leaf.Position, leaf.Direction),
                Color = Color.Green,
                Type = VoxelType.Leaf
            });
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
}