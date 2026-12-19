using System.Numerics;

namespace LilySimulation.Voxels;

public class VoxelGrid
{
    private static Voxel RoundVoxel(Voxel voxel)
    {
        return new Voxel {
            Position = new Vector3((int)MathF.Round(voxel.Position.X), (int)MathF.Round(voxel.Position.Y), (int)MathF.Round(voxel.Position.Z)),
            Color = voxel.Color,
            Type = voxel.Type
            };
    }

    public static List<Voxel> RoundVoxels(List<Voxel> voxels)
    {
        List<Voxel> roundVoxels = new();

        foreach (Voxel voxel in voxels)
        {
            roundVoxels.Add(RoundVoxel(voxel));
        }

        return roundVoxels;
    }
}