using System.Numerics;
using Raylib_cs;

namespace LilySimulation.Voxels;

public struct Voxel
{
    public Vector3 Position;
    public Color Color;
    public VoxelType Type;
}

public enum VoxelType
{
    Root,
    Bulb,
    Stem,
    Leaf,
    Bud,
    Petal,
    Center
}