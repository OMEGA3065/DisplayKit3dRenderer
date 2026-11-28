using DisplayKit.Elements;
using DisplayKit.Enums;
using DisplayKitTesting.Abstractions;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using LabApi.Features.Wrappers;
using NorthwoodLib.Pools;
using UnityEngine;
using Camera = DisplayKitTesting.Abstractions.Camera;
using Logger = LabApi.Features.Console.Logger;
using Random = UnityEngine.Random;

namespace DisplayKitTesting;

public partial class RenderingCanvas
{
    private const int ReservedLines = 4;

    private Player _owner;
    public Camera Camera;

    private static readonly Dictionary<Player, RenderingCanvas> CanvasMap = [];

    private RenderingCanvas(Player player)
    {
        _owner = player;
        Camera = new Camera();
        InitializeComponent();
        Canvas.Spawn(player.ReferenceHub);
        Camera.OnUpdate += RedrawFrame;
    }

    internal static void Init()
    {
        ServerEvents.RoundRestarted += OnRoundRestarted;
        PlayerEvents.Left += OnPlayerLeft;
    }

    private static void OnPlayerLeft(PlayerLeftEventArgs ev) => CanvasMap.Remove(ev.Player);
    private static void OnRoundRestarted() => CanvasMap.Clear();

    public static RenderingCanvas Start(Player player, string data)
    {
        Action drawCall;
        if (!CanvasMap.TryGetValue(player, out var render))
        {
            CanvasMap[player] = render = new RenderingCanvas(player);
        }
        else if (render.Canvas.Observers.TryGetValue(player.ConnectionToClient.connectionId, out var status)
            && status == ObserverStatus.Constructed)
        {
            drawCall = render.Load(data);
            drawCall();
            return render;
        }

        drawCall = render.Load(data);
        render.Canvas.OnPlayerCanvasConstructed += _ => drawCall();
        return render;
    }

    public static bool TryGetRenderer(Player player, out RenderingCanvas canvas)
        => CanvasMap.TryGetValue(player, out canvas);

    private readonly struct LineReference
    {
        public readonly int PointA;
        public readonly int PointB;
        public readonly int RenderableLineIndex;
        public readonly Color Color;

        public LineReference(int a, int b, int index, Color color)
        {
            PointA = a;
            PointB = b;
            RenderableLineIndex = index;
            Color = color;
        }
    }

    private int _lineAssignment = ReservedLines;

    private void ResetLineAssignment()
        => _lineAssignment = ReservedLines;

    private LineReference CreateLine(int pointA, int pointB, Color? color = null)
        => new(pointA, pointB, _lineAssignment++, color ?? Color.white);

    private Color RandomColor => Color.blue; //Random.ColorHSV(0, 1, 1, 1, 1, 1);

    private Vector3[] _sourcePointData = [];
    private RenderablePoint[] _projectedPointData = [];
    private LineReference[] _lineData = [];

    private Action Load(string data)
    {
        Logger.Debug($"Loading... [{data}]");
        _sourcePointData =
        [
            new Vector3(-1, 0, 2),
            new Vector3(1, 0, 2),
            new Vector3(-1, 2, 2),
            new Vector3(1, 2, 2),
            new Vector3(-1, 0, 4),
            new Vector3(1, 0, 4),
            new Vector3(-1, 2, 4),
            new Vector3(1, 2, 4)
        ];

        _projectedPointData = new RenderablePoint[_sourcePointData.Length];

        ResetLineAssignment();
        _lineData =
        [
        // ];
        // [

            // front plane
            CreateLine(0, 1, RandomColor), // bottom
            CreateLine(1, 3, RandomColor), // right
            CreateLine(3, 2, RandomColor), // top
            CreateLine(2, 0, RandomColor), // left

            // back plane
            CreateLine(4, 5, RandomColor), // bottom
            CreateLine(5, 7, RandomColor), // right
            CreateLine(7, 6, RandomColor), // top
            CreateLine(6, 4, RandomColor), // left

            // connectors
            CreateLine(0, 4, RandomColor),
            CreateLine(1, 5, RandomColor),
            CreateLine(2, 6, RandomColor),
            CreateLine(3, 7, RandomColor),

            // points
            // CreateLine(0, 0, Color.red),
            // CreateLine(1, 1, Color.red),
            // CreateLine(2, 2, Color.red),
            // CreateLine(3, 3, Color.red),
            // CreateLine(4, 4, Color.green),
            // CreateLine(5, 5, Color.green),
            // CreateLine(6, 6, Color.green),
            // CreateLine(7, 7, Color.green),
        ];

        ApplyProjection();
        return DrawProjection;
    }

    public void RedrawFrame()
    {
        ApplyProjection();
        DrawProjection();
    }

    private void ApplyProjection()
    {
        for (var i = 0; i < _sourcePointData.Length; i++)
            _projectedPointData[i] = ProjectionManager.ProjectPoint(Camera, _sourcePointData[i]);
    }

    private static bool IsOutOfBounds(RenderablePoint point)
        => !point.Point.HasValue || point.Point.Value.x > 1 || point.Point.Value.y > 1
           || point.Point.Value.x < -1 || point.Point.Value.y < -1;

    private void DrawProjection()
    {
        foreach (var lineReference in _lineData)
        {
            var drawable = DrawableLines[lineReference.RenderableLineIndex];
            var pointA = _projectedPointData[lineReference.PointA];
            var pointB = _projectedPointData[lineReference.PointB];

            if (IsOutOfBounds(pointA) && IsOutOfBounds(pointB))
            {
                drawable.IsVisible = false;
                continue;
            }

            drawable.IsVisible = true;
            drawable.Color = lineReference.Color;
            ProjectionManager.RenderPoint(drawable, pointA, pointB);
        }

        ForceEnableLine(0, Color.red, new Vector2(-1, -1), new Vector2(1, -1));
        ForceEnableLine(1, Color.red, new Vector2(1, -1), new Vector2(1, 1));
        ForceEnableLine(2, Color.red, new Vector2(1, 1), new Vector2(-1, 1));
        ForceEnableLine(3, Color.red, new Vector2(-1, 1), new Vector2(-1, -1));
    }

    private void ForceEnableLine(int index, Color color, Vector2 start, Vector2 end)
    {
        var line = DrawableLines[index];
        line.Color = color;
        line.IsVisible = true;
        ProjectionManager.RenderPoint(
            line,
            new RenderablePoint(start),
            new RenderablePoint(end)
        );
    }
}