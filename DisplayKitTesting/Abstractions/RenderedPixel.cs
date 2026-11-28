using DisplayKit.Elements;
using UnityEngine;
using UnityEngine.UIElements;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting.Abstractions;

public class RenderedPixel
{
    private DisplayCanvas _canvas;
    private DisplayElement _element;

    private Vector2 _pos;

    public Color Color
    {
        get;
        set
        {
            if (field == value) return;
            _element.Background.Color = value;
            field = value;
        }
    }

    public RenderedPixel(DisplayCanvas canvas, Vector2 pos)
    {
        _canvas = canvas;
        _pos = pos;
        _element = canvas.AddElement();
        _element.Transform.TransformOrigin = new TransformOrigin(0, 0);
        _element.Display.Display = DisplayStyle.Flex;
        _element.Flex.Grow = 0f;
        _element.Flex.Shrink = 0f;
        _element.Size.Width = VideoCanvas.Coefficient;
        _element.Size.Height = VideoCanvas.Coefficient;
        _element.Position.Position = Position.Absolute;
        _element.Position.Left = _pos.x * VideoCanvas.Coefficient;
        _element.Position.Top = _pos.y * VideoCanvas.Coefficient;
        _element.Background.Color = Color.black;
    }
}