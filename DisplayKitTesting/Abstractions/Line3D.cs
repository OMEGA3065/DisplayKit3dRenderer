using UnityEngine;

namespace DisplayKitTesting.Abstractions;

public class Line3D
{
    public Vector3 Position { get; set { field = value; IsDirty = true; } }

    public Vector3 Rotation { get; set { field = value; IsDirty = true; } }

    public float Length { get; set { field = value; IsDirty = true; } }

    public bool IsDirty { get; private set; } = true;

    public Line3D(Vector3 position, Vector3 rotation, float length)
    {
        Position = position;
        Rotation = rotation;
        Length = length;
    }

    public void UpdateRender(RenderedLine line)
    {
        if (!IsDirty) return;

    }

}