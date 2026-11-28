using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace DisplayKitTesting.Abstractions;

public class Camera
{
    public float Width
    {
        get;
        set
        {
            PosCoefficient = GetPosCoefficient(Width, Height);
            field = value;
        }
    } = 1920;

    public float Height {
        get;
        set
        {
            PosCoefficient = GetPosCoefficient(Width, Height);
            field = value;
        }
    } = 1080;

    public float PosCoefficient { get; private set; }

    public event Action OnUpdate;

    public Vector3 Position
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            CameraIsDirty = true;
        }
    }

    public Quaternion Rotation
    {
        get;
        set
        {
            if (field.eulerAngles == value.eulerAngles) return;
            field = value;
            CameraIsDirty = true;
        }
    }

    private bool CameraIsDirty
    {
        get;
        set
        {
            if (value) OnUpdate?.Invoke();
            field = value;
        }
    } = true;

    private bool ProjectionIsDirty
    {
        get;
        set
        {
            if (value) OnUpdate?.Invoke();
            field = value;
        }
    } = true;

    public Matrix4x4 CameraMatrix
    {
        get
        {
            if (!CameraIsDirty) return field;
            return field = CalculateMatrix();
        }
    }

    public Matrix4x4 ProjectionMatrix
    {
        get
        {
            if (!ProjectionIsDirty && !CameraIsDirty) return field;
            return field = ProjectionManager.PerspectiveTransform * CameraMatrix;
        }
    }

    private Matrix4x4 CalculateMatrix()
    {
        var rot = Rotation.eulerAngles * Mathf.Deg2Rad;

        var sinX = Mathf.Sin(rot.x);
        var sinY = Mathf.Sin(rot.y);
        var sinZ = Mathf.Sin(rot.z);
        var cosX = Mathf.Cos(rot.x);
        var cosY = Mathf.Cos(rot.y);
        var cosZ = Mathf.Cos(rot.z);

        var inverseTransform = new Matrix4x4(
            new Vector4(1, 0, 0, 0),
            new Vector4(0, 1, 0, 0),
            new Vector4(0, 0, 1, 0),
            new Vector4(-Position.x, -Position.y, -Position.z, 1)
        );

        var rotXTransform = new Matrix4x4(
            new Vector4(1, 0, 0, 0),
            new Vector4(0, cosX, sinX, 0),
            new Vector4(0, -sinX, cosX, 0),
            new Vector4(0, 0, 0, 1)
        );

        var rotYTransform = new Matrix4x4(
            new Vector4(cosY, 0, -sinY, 0),
            new Vector4(0, 1, 0, 0),
            new Vector4(sinY, 0, cosY, 0),
            new Vector4(0, 0, 0, 1)
        );

        var rotZTransform = new Matrix4x4(
            new Vector4(cosZ, sinZ, 0, 0),
            new Vector4(-sinZ, cosZ, 0, 0),
            new Vector4(0, 0, 1, 0),
            new Vector4(0, 0, 0, 1)
        );

        CameraIsDirty = false;

        return rotXTransform * rotYTransform * rotZTransform * inverseTransform;
    }

    private float GetPosCoefficient(float width, float height)
        => Width > Height ? Width / 2f : Height / 2f;

    public Camera()
    {
        PosCoefficient = GetPosCoefficient(Width, Height);
    }
}