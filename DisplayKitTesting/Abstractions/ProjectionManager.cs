using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting.Abstractions;

public static class ProjectionManager
{
    public const float FrontFocalPoint = 200;
    public const float BackFocalPoint = 10;
    public const float PerspectiveWidth = 1.5f;
    public const float PerspectiveHeight = PerspectiveWidth / 1.333333333f;

    public static readonly Matrix4x4 PerspectiveTransform = new(
            new Vector4(PerspectiveWidth, 0, 0, 0),
            new Vector4(0, PerspectiveHeight, 0, 0),
            new Vector4(0, 0, (BackFocalPoint + FrontFocalPoint) / (BackFocalPoint - FrontFocalPoint), 1),
            new Vector4(0, 0, (-2f * BackFocalPoint * FrontFocalPoint) / (BackFocalPoint - FrontFocalPoint), 0)
        );

    public static RenderablePoint ProjectPoint(Camera camera, Vector3 point)
    {
        var transformed = camera.ProjectionMatrix * new Vector4(point.x, point.y, point.z, 1);
        if (transformed.z / transformed.w < -1)
            return RenderablePoint.Empty;

        return new RenderablePoint(new Vector2(
            transformed.x / transformed.w,
            transformed.y / transformed.w
            ));
    }

    public static void RenderPoint(RenderedLine line, RenderablePoint pointA, RenderablePoint pointB)
    {
        if (!pointA.Point.HasValue || !pointB.Point.HasValue) return;

        var p1 = pointA.Point.Value;
        var p2 = pointB.Point.Value;

        if (p1 == p2)
        {
            line.Position = p1;
            line.Rotation = 0;
            line.Length = 1;
            return;
        }

        var direction = p2 - p1;

        line.Position = p1;
        line.Rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        line.Length = direction.magnitude;
    }
}
