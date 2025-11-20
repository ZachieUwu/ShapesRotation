using UnityEngine;

public class GLSphere : GlShapeBase
{
    public float radius = 1f;
    public int lonSegments = 12;
    public int latSegments = 12;

    public float rotX = 0f;
    public float rotY = 0f;

    private Vector3 RotatePoint(Vector3 p)
    {
        return Quaternion.Euler(rotX, rotY, 0f) * p;
    }

    protected override void DrawShape()
    {
        for (int lat = 0; lat <= latSegments; lat++)
        {
            float a = Mathf.PI * lat / latSegments;
            float y = Mathf.Cos(a) * radius;
            float r = Mathf.Sin(a) * radius;

            Vector3 prev = Vector3.zero;

            for (int lon = 0; lon <= lonSegments; lon++)
            {
                float b = 2 * Mathf.PI * lon / lonSegments;

                Vector3 p = new Vector3(
                    Mathf.Cos(b) * r,
                    y,
                    Mathf.Sin(b) * r
                );

                p = RotatePoint(p);

                if (lon > 0) DrawLine(prev, p);
                prev = p;
            }
        }

        for (int lon = 0; lon < lonSegments; lon++)
        {
            float b = 2 * Mathf.PI * lon / lonSegments;
            Vector3 prev = Vector3.zero;

            for (int lat = 0; lat <= latSegments; lat++)
            {
                float a = Mathf.PI * lat / latSegments;
                float y = Mathf.Cos(a) * radius;
                float r = Mathf.Sin(a) * radius;

                Vector3 p = new Vector3(
                    Mathf.Cos(b) * r,
                    y,
                    Mathf.Sin(b) * r
                );

                p = RotatePoint(p);

                if (lat > 0) DrawLine(prev, p);
                prev = p;
            }
        }
    }
}
