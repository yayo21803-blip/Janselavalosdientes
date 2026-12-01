using UnityEngine;

public class ApplyRotation : MonoBehaviour
{
    [ContextMenu("Apply Rotation")]
    void ApplyRotationToMesh()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        if (meshFilter == null) return;

        Mesh mesh = Instantiate(meshFilter.sharedMesh);

        mesh.vertices = System.Array.ConvertAll(
            mesh.vertices,
            v => transform.localRotation * v
        );

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        meshFilter.sharedMesh = mesh;

        transform.localRotation = Quaternion.identity;
    }
}