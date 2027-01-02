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
        set
        {
            if (navMeshData == value)
                return;

            Unregister();
            navMeshData = value;

            // The editor baker assigns Data immediately after adding this component.
            // OnEnable has already run by then, so register here when playing.
            if (isActiveAndEnabled && Application.isPlaying)
                Register();
        }
    }

    private void OnEnable()
    {
        if (Application.isPlaying)
            Register();
    }

    private void OnDisable()
    {
        Unregister();
    }

    private void Register()
    {
        if (navMeshData != null && !instance.valid)
            instance = NavMesh.AddNavMeshData(navMeshData);
    }

    private void Unregister()
    {
        if (!instance.valid)
            return;

        instance.Remove();
        instance = default;
    }
}
