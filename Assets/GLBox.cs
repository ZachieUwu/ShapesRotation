using UnityEngine;

public class GLBox : GlShapeBase
{
    public Vector3 size = new Vector3(1, 1, 1);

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
        float w = size.x / 2f;
        float h = size.y / 2f;
        float d = size.z / 2f;

        Vector3[] v = new Vector3[8];
        v[0] = RotatePoint(new Vector3(-w, -h, -d));
        v[1] = RotatePoint(new Vector3(w, -h, -d));
        v[2] = RotatePoint(new Vector3(w, -h, d));
        v[3] = RotatePoint(new Vector3(-w, -h, d));
        v[4] = RotatePoint(new Vector3(-w, h, -d));
        v[5] = RotatePoint(new Vector3(w, h, -d));
        v[6] = RotatePoint(new Vector3(w, h, d));
        v[7] = RotatePoint(new Vector3(-w, h, d));

        DrawLine(v[0], v[1]);
        DrawLine(v[1], v[2]);
        DrawLine(v[2], v[3]);
        DrawLine(v[3], v[0]);

        DrawLine(v[4], v[5]);
        DrawLine(v[5], v[6]);
        DrawLine(v[6], v[7]);
        DrawLine(v[7], v[4]);

        DrawLine(v[0], v[4]);
        DrawLine(v[1], v[5]);
        DrawLine(v[2], v[6]);
        DrawLine(v[3], v[7]);
    }
}
