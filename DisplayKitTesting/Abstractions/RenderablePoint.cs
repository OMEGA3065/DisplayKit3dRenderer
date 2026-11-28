using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace DisplayKitTesting.Abstractions;

public readonly struct RenderablePoint
{
    public static readonly RenderablePoint Empty = new();

    public Vector2? Point { get; } = null;

    public RenderablePoint(Vector2 point)
    {
        Point = point;
    }

    public RenderablePoint() {}
}