using UnityEngine;

public class ModelDimensions : MonoBehaviour
{
    void Start()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            Debug.Log("No se encontraron modelos con Renderer.");
            return;
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
        }

        Debug.Log("Dimensiones del modelo:");
        Debug.Log("Ancho: " + bounds.size.x + " unidades");
        Debug.Log("Alto: " + bounds.size.y + " unidades");
        Debug.Log("Profundidad: " + bounds.size.z + " unidades");
    }
}
