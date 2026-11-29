using DisplayKit.Elements;
using UnityEngine;
using UnityEngine.UIElements;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting.Abstractions;

public class RenderedAveragePixel : DeadPixel
{
    private DisplayCanvas _canvas;
    private DisplayElement _element;

    private Vector2 _pos;

    private int _colorIndex = 0;
    private Color[] _colors = new Color[4];

    public override Color Color
    {
        get;
        set
        {
            _colors[_colorIndex] = value;
            if (_colorIndex++ < 3) return;

            var newColor = new Color(
                (_colors[0].r + _colors[1].r + _colors[2].r + _colors[3].r) / 4f,
                (_colors[0].g + _colors[1].g + _colors[2].g + _colors[3].g) / 4f,
                (_colors[0].b + _colors[1].b + _colors[2].b + _colors[3].b) / 4f
                );
            _colorIndex = 0;
            if (field == newColor) return;
            _element.Background.Color = newColor;
            field = newColor;
        }
    }

    public RenderedAveragePixel(DisplayCanvas canvas, Vector2 pos, float coefficient)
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