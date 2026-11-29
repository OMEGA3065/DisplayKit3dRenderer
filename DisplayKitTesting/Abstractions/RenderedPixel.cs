using DisplayKit.Elements;
using UnityEngine;
using UnityEngine.UIElements;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting.Abstractions;

public class RenderedPixel : DeadPixel
{
    private DisplayCanvas _canvas;
    private DisplayElement _element;

    private Vector2 _pos;

    public override Color Color
    {
        get;
        set
        {
            if (field == value) return;
            _element.Background.Color = value;
            field = value;
        }
    }

    public RenderedPixel(DisplayCanvas canvas, Vector2 pos, float coefficient)
    {
        _canvas = canvas;
        _pos = pos;
        _element = canvas.AddElement();
        _element.Transform.TransformOrigin = new TransformOrigin(0, 0);
        _element.Display.Display = DisplayStyle.Flex;
        _element.Flex.Grow = 0f;
        _element.Flex.Shrink = 0f;
        _element.Size.Width = coefficient;
        _element.Size.Height = coefficient;
        _element.Position.Position = Position.Absolute;
        _element.Position.Left = _pos.x;
        _element.Position.Top = _pos.y;
        _element.Background.Color = Color.black;
    }
}