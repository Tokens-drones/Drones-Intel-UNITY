using UnityEngine;
using UnityEditor;

public static class DiagnosticarObstaculos
{
    [MenuItem("Tokens/Diagnosticar obstáculos")]
    static void Diagnosticar()
    {
        Debug.Log("===== DIAGNÓSTICO =====");
        Debug.Log("Objetos seleccionados: " + Selection.gameObjects.Length);

        foreach (GameObject go in Selection.gameObjects)
        {
            Collider[] colliders =
                go.GetComponentsInChildren<Collider>(true);

            Renderer[] renderers =
                go.GetComponentsInChildren<Renderer>(true);

            Debug.Log(
                go.name +
                " | Colliders: " + colliders.Length +
                " | Renderers: " + renderers.Length
            );

            foreach (Collider col in colliders)
            {
                Debug.Log(
                    "Collider: " + col.name +
                    " | Tipo: " + col.GetType().Name +
                    " | Activo: " + col.enabled
                );
            }
        }

        Debug.Log("===== FIN DEL DIAGNÓSTICO =====");
    }
}
