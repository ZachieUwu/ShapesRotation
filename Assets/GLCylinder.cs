using UnityEngine;

public class GLCylinder : GlShapeBase
{
    public float radius = 1f;
    public float height = 2f;
    public int segments = 16;

    public float rotX = 0f;
    public float rotY = 0f;
    private Vector3 RotatePoint(Vector3 p)
    {
        return Quaternion.Euler(rotX, rotY, 0f) * p;
    }

    protected override void DrawShape()
    {
        float halfH = height / 2f;
        float step = Mathf.PI * 2f / segments;

        Vector3[] bottom = new Vector3[segments];
        Vector3[] top = new Vector3[segments];

        for (int i = 0; i < segments; i++)
        {
            float angle = i * step;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            bottom[i] = RotatePoint(new Vector3(x, -halfH, z));
            top[i] = RotatePoint(new Vector3(x, halfH, z));
        }

        for (int i = 0; i < segments; i++)
        {
            int next = (i + 1) % segments;

            DrawLine(bottom[i], bottom[next]);

            DrawLine(top[i], top[next]);

            DrawLine(bottom[i], top[i]);
        }
    }
}
