using UnityEngine;
using UnityEngine.UIElements;
using DisplayKit.Elements;
using DisplayKitTesting.Abstractions;

namespace DisplayKitTesting;

public partial class RenderingCanvas
{
    private const int LineCount = short.MaxValue;

    private DisplayCanvas Canvas;
    private RenderedLine[] DrawableLines = new RenderedLine[LineCount];

    private void InitializeComponent()
    {
        // Canvas
        Canvas = DisplayCanvas.Create();
        Canvas.Flex.Grow = 1f;
        Canvas.

        for (var i = 0; i < LineCount; i++)
            DrawableLines[i] = new RenderedLine(CreateLine());
    }

    private DisplayElement CreateLine()
    {
        var element = Canvas.AddElement();
        element.Display.Display = DisplayStyle.None;
        element.Flex.Grow = 0f;
        element.Flex.Shrink = 0f;
        element.Size.Height = Length.Pixels(1);
        element.Size.Width = Length.Pixels(100);
        element.Position.Position = Position.Absolute;
        element.Background.Color = new Color(1f, 1f, 1f, 1f);
        element.Transform.Translate = new Translate(
                Length.Pixels(150), Length.Pixels(150)
            );
        element.Transform.TransformOrigin = new TransformOrigin(0, 0, 0f);

        return element;
    }
}
