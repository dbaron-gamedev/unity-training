using UnityEngine;

public class GPUInstancing : MonoBehaviour
{
    public Mesh mesh;
    public Material material;

    public int instanceCount = 1000;
    public float spacing = 2f;

    private Matrix4x4[] matrices;

    void Start()
    {
        matrices = new Matrix4x4[instanceCount];

        int columns = Mathf.CeilToInt(Mathf.Sqrt(instanceCount));

        for (int i = 0; i < instanceCount; i++)
        {
            Vector3 position = new Vector3(
                (i % columns) * spacing,
                0f,
                (i / columns) * spacing
            );

            matrices[i] = Matrix4x4.TRS(
                position,
                Quaternion.identity,
                Vector3.one
            );
        }
    }

    void Update()
    {
        RenderParams renderParams = new RenderParams(material);

        Graphics.RenderMeshInstanced(
            renderParams,
            mesh,
            0,
            matrices
        );
    }
}