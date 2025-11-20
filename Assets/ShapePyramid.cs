using UnityEngine;

public class ShapePyramid : GlShapeBase
{
    public float baseSize = 1f;
    public float height = 1.5f;

    public float rotX = 0f;
    public float rotY = 0f;

    public void Rotate(float x, float y)
    {
        rotX += x;
        rotY += y;
    }

    private Vector3 RotatePoint(Vector3 p)
    {
        return Quaternion.Euler(rotX, rotY, 0f) * p;
    }

    protected override void DrawShape()
    {
        float s = baseSize / 2f;

        Vector3 v0 = RotatePoint(new Vector3(-s, 0, -s));
        Vector3 v1 = RotatePoint(new Vector3(s, 0, -s));
        Vector3 v2 = RotatePoint(new Vector3(s, 0, s));
        Vector3 v3 = RotatePoint(new Vector3(-s, 0, s));

        Vector3 top = RotatePoint(new Vector3(0, height, 0));

        DrawLine(v0, v1);
        DrawLine(v1, v2);
        DrawLine(v2, v3);
        DrawLine(v3, v0);

        DrawLine(v0, top);
        DrawLine(v1, top);
        DrawLine(v2, top);
        DrawLine(v3, top);
    }
}