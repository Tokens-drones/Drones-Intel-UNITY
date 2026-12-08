
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera[] cameras;

    private int currentCamera = 0;

    void Start()
    {
        ActivateCamera(0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ActivateCamera(0);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ActivateCamera(1);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ActivateCamera(2);
        }
    }

    void ActivateCamera(int index)
    {
        if (index < 0 || index >= cameras.Length)
            return;

        for (int i = 0; i < cameras.Length; i++)
        {
            if (cameras[i] != null)
            {
                cameras[i].enabled = (i == index);
            }
        }

        currentCamera = index;

        Debug.Log("Cámara activa: Dron " + (index + 1));
    }
}
