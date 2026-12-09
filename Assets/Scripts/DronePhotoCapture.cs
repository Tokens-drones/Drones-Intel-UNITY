using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Captura de imagenes desde la camara asignada a un dron.
// Componente independiente: no modifica DroneManager ni CameraSwitcher.
// Expone el metodo CapturePhotoBytes() para obtener los bytes JPG listos
// y poder conectarlos mas adelante a un WebSocket u otro modulo
// sin reescribir la captura.
public class DronePhotoCapture : MonoBehaviour
{
    [Header("Dron y camara")]
    public int droneId = 0;
    public Camera droneCamera;

    [Header("Captura automatica y manual")]
    [Tooltip("Segundos entre capturas. 0 desactiva la captura automatica.")]
    public float captureInterval = 0f;
    [Tooltip("Tecla para tomar una foto manualmente.")]
    public KeyCode manualKey = KeyCode.P;

    [Header("Resolucion y calidad")]
    public int width = 640;
    public int height = 480;
    [Range(1, 100)]
    public int jpgQuality = 75;

    [Header("Guardado en disco")]
    [Tooltip("Si esta activo guarda la ultima foto en disco para verificarla.")]
    public bool saveToDisk = true;
    public string folderName = "DronePhotos";

    // Textura intermedia donde la camara dibuja la escena.
    private RenderTexture renderTexture;

    // Textura de CPU donde se leen los pixeles para codificar el JPG.
    private Texture2D textureBuffer;

    // Temporizador de la captura automatica.
    private float timer;
    private void Update()
    {
        if (manualKey != KeyCode.None && Input.GetKeyDown(manualKey))
        {
            Debug.Log("[FOTO] Se presionó la tecla P");
            byte[] foto = CapturePhotoBytes();

            if (foto != null)
                Debug.Log("[FOTO] Captura exitosa: " + foto.Length + " bytes");
            else
                Debug.LogError("[FOTO] La captura devolvió NULL");
        }

        if (captureInterval <= 0f)
            return;

        timer += Time.deltaTime;

        if (timer >= captureInterval)
        {
            timer = 0f;
            Debug.Log("[FOTO] Captura automática");
            CapturePhotoBytes();
        }
    }


    // Renderiza la camara del dron, la convierte a JPG y devuelve los bytes.
    // Si saveToDisk esta activo, ademas guarda la foto en disco.
    // Debe llamarse desde Update, entrada de usuario o callbacks externos,
    // nunca desde callbacks de renderizado (URP lo prohibe).
    public byte[] CapturePhotoBytes()
    {
        if (droneCamera == null)
        {
            Debug.LogWarning("[DronePhotoCapture] Dron " + droneId + ": no hay camara asignada.");
            return null;
        }

        // Crea la RenderTexture y la textura de apoyo si no existen.
        EnsureResources();

        // Dibuja la vista de la camara dentro de la RenderTexture.
        if (!RenderCameraToTexture())
            return null;

        // Lee los pixeles de la RenderTexture hacia la textura de CPU.
        RenderTexture previousActive = RenderTexture.active;
        RenderTexture.active = renderTexture;
        textureBuffer.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        textureBuffer.Apply();
        RenderTexture.active = previousActive;

        // Convierte la textura a JPG con la calidad configurada.
        byte[] jpgBytes = textureBuffer.EncodeToJPG(jpgQuality);
        if (jpgBytes == null)
        {
            Debug.LogError("[DronePhotoCapture] Dron " + droneId + ": no se pudo codificar el JPG.");
            return null;
        }

        Debug.Log("[DronePhotoCapture] Dron " + droneId + ": foto capturada (" + jpgBytes.Length + " bytes).");

        if (saveToDisk)
            SaveBytesToDisk(jpgBytes);

        return jpgBytes;
    }

    // Renderiza la camara hacia la RenderTexture usando la API de Unity 6 / URP.
    // No toca camera.targetTexture, por lo que la vista en pantalla no se interrumpe.
    private bool RenderCameraToTexture()
    {
        UniversalRenderPipeline.SingleCameraRequest request = new UniversalRenderPipeline.SingleCameraRequest();

        // Si la camara esta desactivada (CameraSwitcher apaga las inactivas)
        // se habilita solo durante esta llamada y luego se restaura el estado.
        bool wasEnabled = droneCamera.enabled;
        if (!wasEnabled)
            droneCamera.enabled = true;

        bool supported = RenderPipeline.SupportsRenderRequest(droneCamera, request);

        if (supported)
        {
            request.destination = renderTexture;
            RenderPipeline.SubmitRenderRequest(droneCamera, request);
        }
        else
        {
            Debug.LogError("[DronePhotoCapture] Dron " + droneId + ": la camara no soporta render request.");
        }

        if (!wasEnabled)
            droneCamera.enabled = false;

        return supported;
    }

    // Crea o ajusta la RenderTexture (640x480 por defecto) y la textura de apoyo.
    private void EnsureResources()
    {
        if (renderTexture == null || renderTexture.width != width || renderTexture.height != height)
        {
            if (renderTexture != null)
            {
                renderTexture.Release();
                Destroy(renderTexture);
            }

            renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            renderTexture.Create();
        }

        if (textureBuffer == null || textureBuffer.width != width || textureBuffer.height != height)
        {
            if (textureBuffer != null)
                Destroy(textureBuffer);

            textureBuffer = new Texture2D(width, height, TextureFormat.RGB24, false);
        }
    }

    // Guarda los bytes JPG en la carpeta configurada.
    private void SaveBytesToDisk(byte[] jpgBytes)
    {
        // Obtiene la carpeta raíz del proyecto de Unity
        string projectPath = Directory.GetParent(Application.dataPath).FullName;

        // Crea la carpeta FotosDrones dentro del proyecto
        string folderPath = Path.Combine(projectPath, "FotosDrones");

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        // Nombre único para cada fotografía
        string fileName = $"drone_{droneId}_{System.DateTime.Now:yyyyMMdd_HHmmss_fff}.jpg";

        string fullPath = Path.Combine(folderPath, fileName);

        // Guarda la fotografía
        File.WriteAllBytes(fullPath, jpgBytes);

        Debug.Log("[DronePhotoCapture] Foto guardada en: " + fullPath);
    }

    // Libera las texturas al destruir el componente.
    private void OnDestroy()
    {
        if (renderTexture != null)
        {
            renderTexture.Release();
            Destroy(renderTexture);
        }

        if (textureBuffer != null)
            Destroy(textureBuffer);
    }
}
