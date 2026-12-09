using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera[] cameras;

    void Start()
    {
        if (cameras.Length < 3)
        {
            Debug.LogError("Asigna las tres cámaras en el Inspector.");
            return;
        }


        // Cámara 1: arriba a la izquierda
        cameras[0].rect = new Rect(0f, 0.5f, 0.5f, 0.5f);

        // Cámara 2: arriba a la derecha
        cameras[1].rect = new Rect(0.5f, 0.5f, 0.5f, 0.5f);

        // Cámara 3: abajo, ocupando todo el ancho
        cameras[2].rect = new Rect(0f, 0f, 1f, 0.5f);

        // Activar las tres cámaras
        foreach (Camera cam in cameras)
        {
            cam.enabled = true;
        }
    }
}
