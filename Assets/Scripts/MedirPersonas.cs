using UnityEngine;

public class MedirPersonas : MonoBehaviour
{
    [ContextMenu("Calcular dimensiones de las personas")]
    public void CalcularDimensiones()
    {
        Debug.Log("Iniciando medición de personas: " + gameObject.name);

        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        Debug.Log("Renderers encontrados: " + renderers.Length);

        if (renderers.Length == 0)
        {
            Debug.LogError("No se encontraron Renderer en las personas.");
            return;
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer r in renderers)
        {
            bounds.Encapsulate(r.bounds);
        }

        Debug.Log("======= DIMENSIONES DE LAS PERSONAS =======");
        Debug.Log("Ancho X: " + bounds.size.x + " unidades");
        Debug.Log("Alto Y: " + bounds.size.y + " unidades");
        Debug.Log("Profundidad Z: " + bounds.size.z + " unidades");
        Debug.Log("===========================================");
    }
}
