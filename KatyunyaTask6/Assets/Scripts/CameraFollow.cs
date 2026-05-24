using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;  // —сылка на игрока
    public Vector3 offset;    // —мещение камеры относительно игрока

    void Start()
    {
    }

    void LateUpdate()
    {
        transform.position = player.position + offset;
        // ≈сли нужно, можно добавить плавное движение камеры, например:
        // transform.position = Vector3.Lerp(transform.position, player.position + offset, Time.deltaTime * 5f);
    }
}
