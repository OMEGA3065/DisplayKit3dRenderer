using UnityEngine;
using UnityEngine.UIElements;
using DisplayKit.Elements;
using DisplayKit.Enums;
using DisplayKitTesting.Abstractions;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting;

public partial class DoomCanvas
{
    private const int UpscaleCutoff = 168;
    private const int WidthPixels = 320;
    private const int HeightPixels = 200;

    private DisplayCanvas Canvas;
    private DeadPixel[,] DrawablePixels = new DeadPixel[WidthPixels,HeightPixels];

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
            var deadRow = i % 2 == 1;
            for (var j = 0; j < HeightPixels; j++)
            {
                if (j >= UpscaleCutoff)
                {
                    DrawablePixels[i, j] = new RenderedPixel(Canvas, new Vector2(
                        (i - HalfWidth), (j - HalfHeight)
                    ) * 5, 5f);
                    continue;
                }

                if (j % 2 == 1 || deadRow)
                {
                    DrawablePixels[i, j] = new DeadPixel();
                    continue;
                }

                DrawablePixels[i, j] = new RenderedAveragePixel(Canvas, new Vector2(
                        (i - HalfWidth), (j - HalfHeight)
                    ) * 5, 10f);
            }
        }
    }
}
