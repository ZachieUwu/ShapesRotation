using UnityEngine;

[RequireComponent(typeof(Camera))]
public abstract class GlShapeBase : MonoBehaviour
{
    public Material lineMaterial;
    public Color color = Color.red;
    public Vector3 position = Vector3.zero;
    public float screenScale = 200f; // controls how big shapes appear

    protected virtual void Start()
    {
        if (!lineMaterial)
        {
            Shader shader = Shader.Find("Hidden/Internal-Colored");
            lineMaterial = new Material(shader)
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            lineMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            lineMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            lineMaterial.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
            lineMaterial.SetInt("_ZWrite", 0);
        }
    }

    void OnPostRender()
    {
        if (!lineMaterial) return;

        lineMaterial.SetPass(0);
        GL.PushMatrix();
        GL.LoadPixelMatrix(0, Screen.width, 0, Screen.height);
        GL.Begin(GL.LINES);
        GL.Color(color);
        DrawShape();
        GL.End();
        GL.PopMatrix();
    }

    protected Vector3 Project(Vector3 v)
    {
        if (PerspectiveCamera.Instance == null)
            return v;

        // Apply perspective
        float p = PerspectiveCamera.Instance.GetPerspective(v.z);
        Vector3 projected = new Vector3(v.x * p, v.y * p, 0);

        // Scale up for visibility and center on screen
        projected.x = Screen.width / 2f + projected.x * screenScale;
        projected.y = Screen.height / 2f + projected.y * screenScale;

        return projected;
    }

    protected void DrawLine(Vector3 a, Vector3 b)
    {
        a = Project(a + position);
        b = Project(b + position);
        GL.Vertex(a);
        GL.Vertex(b);
    }

    protected abstract void DrawShape();
}
