using UnityEngine;

public class CameraController : MonoBehaviour
{
    PlayerController player;

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
    }

    void LateUpdate()
    {
        if (player == null) return;
        Vector3 p = transform.position;
        p.y = player.transform.position.y;   // 只同步 Y，不平滑
        transform.position = p;
    }
}