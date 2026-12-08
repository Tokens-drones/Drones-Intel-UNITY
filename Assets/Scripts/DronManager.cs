using UnityEngine;

public class DroneManager : MonoBehaviour
{
    public Transform[] drones;

    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float verticalSpeed = 3f;

    [Header("Rotación")]
    public float rotationSpeed = 80f;
    public float tiltSpeed = 60f;

    private int activeDrone = 0;

    void Update()
    {
        SelectDrone();

        if (drones == null || drones.Length == 0)
            return;

        if (activeDrone >= drones.Length || drones[activeDrone] == null)
            return;

        MoveDrone();
        RotateDrone();
    }

    void SelectDrone()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            activeDrone = 0;

        if (Input.GetKeyDown(KeyCode.Alpha2) && drones.Length > 1)
            activeDrone = 1;

        if (Input.GetKeyDown(KeyCode.Alpha3) && drones.Length > 2)
            activeDrone = 2;
    }

    void MoveDrone()
    {
        Transform drone = drones[activeDrone];

        float horizontal = 0f;
        float forward = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.A))
            horizontal = -1f;
        if (Input.GetKey(KeyCode.D))
            horizontal = 1f;
        if (Input.GetKey(KeyCode.W))
            forward = 1f;
        if (Input.GetKey(KeyCode.S))
            forward = -1f;

        if (Input.GetKey(KeyCode.Space))
            vertical = 1f;
        if (Input.GetKey(KeyCode.LeftControl))
            vertical = -1f;

        Vector3 movement =
            drone.right * horizontal +
            drone.forward * forward +
            Vector3.up * vertical;

        drone.position += movement * moveSpeed * Time.deltaTime;
    }

    void RotateDrone()
    {
        Transform drone = drones[activeDrone];

        float yaw = 0f;
        float pitch = 0f;

        if (Input.GetKey(KeyCode.LeftArrow))
            yaw = -1f;
        if (Input.GetKey(KeyCode.RightArrow))
            yaw = 1f;

        if (Input.GetKey(KeyCode.UpArrow))
            pitch = -1f;
        if (Input.GetKey(KeyCode.DownArrow))
            pitch = 1f;

        drone.Rotate(
            pitch * tiltSpeed * Time.deltaTime,
            yaw * rotationSpeed * Time.deltaTime,
            0f,
            Space.Self
        );
    }
}
