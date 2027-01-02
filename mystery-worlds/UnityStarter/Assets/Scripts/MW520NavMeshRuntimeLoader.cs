using UnityEngine;
using UnityEngine.AI;

// Keeps the generated NavMeshData referenced by the scene and registers it at runtime.
[DisallowMultipleComponent]
public sealed class MW520NavMeshRuntimeLoader : MonoBehaviour
{
    [SerializeField] private NavMeshData navMeshData;
    private NavMeshDataInstance instance;

    public NavMeshData Data
    {
        get => navMeshData;
        set => navMeshData = value;
    }

    private void OnEnable()
    {
        if (navMeshData != null && !instance.valid)
            instance = NavMesh.AddNavMeshData(navMeshData);
    }

    private void OnDisable()
    {
        if (instance.valid)
            instance.Remove();
    }
}
