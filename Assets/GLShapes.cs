using UnityEngine;

public class GLShapes : MonoBehaviour
{
    public Material lineMaterial;

    void Start()
    {
        if (!lineMaterial)
        {
            Shader shader = Shader.Find("Hidden/Internal-Colored");
            lineMaterial = new Material(shader);
            lineMaterial.hideFlags = HideFlags.HideAndDontSave;
            lineMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            lineMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            lineMaterial.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
            lineMaterial.SetInt("_ZWrite", 0);
        }
    }

    void OnPostRender()
    {
        lineMaterial.SetPass(0);

        DrawPyramid(Vector3.zero, 1f, 1f);
        DrawCylinder(new Vector3(3, 0, 0), 0.5f, 2f, 12);
        DrawBox(new Vector3(-3, 0, 0), 1f, 2f, 1f);
        DrawSphere(new Vector3(0, 0, -3), 1f, 12, 12);
    }

    void DrawPyramid(Vector3 pos, float size, float height)
    {
        GL.Begin(GL.TRIANGLES);
        GL.Color(Color.red);

        Vector3[] baseVerts = {
            pos + new Vector3(-size, 0, -size),
            pos + new Vector3(size, 0, -size),
            pos + new Vector3(size, 0, size),
            pos + new Vector3(-size, 0, size)
        };

        Vector3 top = pos + new Vector3(0, height, 0);

        // Base
        GL.Vertex(baseVerts[0]); GL.Vertex(baseVerts[1]); GL.Vertex(baseVerts[2]);
        GL.Vertex(baseVerts[0]); GL.Vertex(baseVerts[2]); GL.Vertex(baseVerts[3]);

        // Sides
        for (int i = 0; i < 4; i++)
        {
            GL.Vertex(baseVerts[i]);
            GL.Vertex(baseVerts[(i + 1) % 4]);
            GL.Vertex(top);
        }

        GL.End();
    }

    void DrawCylinder(Vector3 pos, float radius, float height, int segments)
    {
        GL.Begin(GL.TRIANGLES);
        GL.Color(Color.green);

        float angleStep = 360f / segments * Mathf.Deg2Rad;
        float halfH = height / 2f;

        for (int i = 0; i < segments; i++)
        {
            float a0 = i * angleStep;
            float a1 = (i + 1) * angleStep;

            Vector3 p0 = pos + new Vector3(Mathf.Cos(a0) * radius, -halfH, Mathf.Sin(a0) * radius);
            Vector3 p1 = pos + new Vector3(Mathf.Cos(a1) * radius, -halfH, Mathf.Sin(a1) * radius);
            Vector3 p2 = pos + new Vector3(Mathf.Cos(a0) * radius, halfH, Mathf.Sin(a0) * radius);
            Vector3 p3 = pos + new Vector3(Mathf.Cos(a1) * radius, halfH, Mathf.Sin(a1) * radius);

            // Side quad
            GL.Vertex(p0); GL.Vertex(p2); GL.Vertex(p1);
            GL.Vertex(p1); GL.Vertex(p2); GL.Vertex(p3);
        }

        GL.End();
    }

    void DrawBox(Vector3 pos, float w, float h, float d)
    {
        Vector3[] v = new Vector3[8];
        v[0] = pos + new Vector3(-w, -h, -d);
        v[1] = pos + new Vector3(w, -h, -d);
        v[2] = pos + new Vector3(w, -h, d);
        v[3] = pos + new Vector3(-w, -h, d);
        v[4] = pos + new Vector3(-w, h, -d);
        v[5] = pos + new Vector3(w, h, -d);
        v[6] = pos + new Vector3(w, h, d);
        v[7] = pos + new Vector3(-w, h, d);

        GL.Begin(GL.TRIANGLES);
        GL.Color(Color.blue);

        // Bottom
        GL.Vertex(v[0]); GL.Vertex(v[1]); GL.Vertex(v[2]);
        GL.Vertex(v[0]); GL.Vertex(v[2]); GL.Vertex(v[3]);

        // Top
        GL.Vertex(v[4]); GL.Vertex(v[6]); GL.Vertex(v[5]);
        GL.Vertex(v[4]); GL.Vertex(v[7]); GL.Vertex(v[6]);

        // Sides
        GL.Vertex(v[0]); GL.Vertex(v[4]); GL.Vertex(v[1]);
        GL.Vertex(v[1]); GL.Vertex(v[4]); GL.Vertex(v[5]);

        GL.Vertex(v[1]); GL.Vertex(v[5]); GL.Vertex(v[2]);
        GL.Vertex(v[2]); GL.Vertex(v[5]); GL.Vertex(v[6]);

        GL.Vertex(v[2]); GL.Vertex(v[6]); GL.Vertex(v[3]);
        GL.Vertex(v[3]); GL.Vertex(v[6]); GL.Vertex(v[7]);

        GL.Vertex(v[3]); GL.Vertex(v[7]); GL.Vertex(v[0]);
        GL.Vertex(v[0]); GL.Vertex(v[7]); GL.Vertex(v[4]);

        GL.End();
    }

    void DrawSphere(Vector3 pos, float radius, int lonSegments, int latSegments)
    {
        GL.Begin(GL.TRIANGLES);
        GL.Color(Color.yellow);

        for (int lat = 0; lat < latSegments; lat++)
        {
            float a0 = Mathf.PI * lat / latSegments;
            float a1 = Mathf.PI * (lat + 1) / latSegments;

            for (int lon = 0; lon < lonSegments; lon++)
            {
                float b0 = 2 * Mathf.PI * lon / lonSegments;
                float b1 = 2 * Mathf.PI * (lon + 1) / lonSegments;

                Vector3 p0 = pos + SphericalToCartesian(radius, a0, b0);
                Vector3 p1 = pos + SphericalToCartesian(radius, a0, b1);
                Vector3 p2 = pos + SphericalToCartesian(radius, a1, b0);
                Vector3 p3 = pos + SphericalToCartesian(radius, a1, b1);

                GL.Vertex(p0); GL.Vertex(p2); GL.Vertex(p1);
                GL.Vertex(p1); GL.Vertex(p2); GL.Vertex(p3);
            }
        }

        GL.End();
    }

    Vector3 SphericalToCartesian(float r, float theta, float phi)
    {
        float y = Mathf.Cos(theta) * r;
        float x = Mathf.Sin(theta) * Mathf.Cos(phi) * r;
        float z = Mathf.Sin(theta) * Mathf.Sin(phi) * r;
        return new Vector3(x, y, z);
    }
}

