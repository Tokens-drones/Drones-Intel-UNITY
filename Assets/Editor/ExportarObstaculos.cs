using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ExportarObstaculos
{
    [MenuItem("Tokens/Exportar obstáculos")]
    static void Exportar()
    {
        var ci = CultureInfo.InvariantCulture;
        var items = new StringBuilder("[\n");

        int n = 0;

        foreach (var go in Selection.gameObjects)
        {
            Renderer[] renderers =
                go.GetComponentsInChildren<Renderer>(true);

            foreach (var r in renderers)
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy)
                    continue;

                Bounds b = r.bounds;

                if (n++ > 0)
                    items.Append(",\n");

                items.Append(string.Format(ci,
                    "  {{\"name\":\"{0}\", \"center\":[{1:F2},{2:F2},{3:F2}], \"size\":[{4:F2},{5:F2},{6:F2}]}}",
                    r.gameObject.name,
                    b.center.x, b.center.y, b.center.z,
                    b.size.x, b.size.y, b.size.z
                ));
            }
        }

        items.Append("\n]\n");

        string path = EditorUtility.SaveFilePanel(
            "Guardar obstáculos",
            "",
            "obstaculos.json",
            "json"
        );

        if (string.IsNullOrEmpty(path))
            return;

        File.WriteAllText(path, items.ToString());

        Debug.Log("[Obstáculos] " + n +
                  " elementos exportados a: " + path);
    }
}
