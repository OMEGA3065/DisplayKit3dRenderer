using UnityEngine;
using UnityEngine.UIElements;
using DisplayKit.Elements;
using DisplayKit.Enums;
using DisplayKitTesting.Abstractions;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting;

public partial class VideoCanvas
{
    public const int Coefficient = 4;
    private const int WidthPixels = 1920 / Coefficient;
    private const int HeightPixels = 1080 / Coefficient;

    private DisplayCanvas Canvas;
    private RenderedPixel[,] DrawablePixels = new RenderedPixel[WidthPixels,HeightPixels];

    private void InitializeComponent()
    {
        // Canvas
        Canvas = DisplayCanvas.Create();
        Canvas.DefaultVisibility = CanvasVisibility.Visible;
        Canvas.Flex.Grow = 0f;
        Canvas.Position.Top = new Length(50f, LengthUnit.Percent);
        Canvas.Position.Left = new Length(50f, LengthUnit.Percent);
        Canvas.Position.Position = Position.Absolute;
        Canvas.Flex.Shrink = 0f;

        const float HalfWidth = WidthPixels / 2f;
        const float HalfHeight = HeightPixels / 2f;

        for (var i = 0; i < WidthPixels; i++)
        {
            for (var j = 0; j < HeightPixels; j++)
            {
                DrawablePixels[i, j] = new RenderedPixel(Canvas, new Vector2(
                        (i - HalfWidth), (j - HalfHeight)
                    ) * Coefficient, Coefficient);
            }
        }
    }
}
