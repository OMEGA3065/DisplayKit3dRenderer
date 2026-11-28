using DisplayKit.Elements;
using UnityEngine;
using UnityEngine.UIElements;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting.Abstractions;

public class RenderedLine(Camera camera, DisplayElement element)
{
    public bool IsVisible
    {
        get;
        set
        {
            if (value != field)
                element.Display.Display = value ? DisplayStyle.Flex : DisplayStyle.None;
            field = value;
        }
    }

    public Vector2 Position
    {
        get;
        set
        {
            if (!Mathf.Approximately(value.x, field.x))
                element.Position.Left = UnityEngine.UIElements.Length.Pixels(value.x * camera.PosCoefficient);
            if (!Mathf.Approximately(value.y, field.y))
                element.Position.Top = UnityEngine.UIElements.Length.Pixels(value.y * camera.PosCoefficient);
            field = value;
        }
    }

    public float Rotation
    {
        get;
        set
        {
            if (!Mathf.Approximately(value, field))
                element.Transform.Rotate = new UnityEngine.UIElements.Rotate(Angle.Degrees(value));
            field = value;
        }
    }

    public float Length
    {
        get;
        set
        {
            if (!Mathf.Approximately(value, field))
                element.Size.Width = UnityEngine.UIElements.Length.Pixels(value * camera.PosCoefficient);
            field = value;
        }
    }

    public Color Color
    {
        get;
        set
        {
            if (field != value)
                element.Background.Color = value;
            field = value;
        }
    }
}