using UnityEngine;

namespace DisplayKitTesting.Abstractions;

public class DeadPixel : IColorablePixel
{
    public virtual Color Color
    {
        get => Color.black;
        set {}
    }
}