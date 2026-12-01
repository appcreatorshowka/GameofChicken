
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;

    [Header("Camera Offset")]
    [SerializeField] float offsetX = 2f;
    [SerializeField] float offsetY = 1f;

    void LateUpdate()
    {
        if (target == null) return;

        transform.position = new Vector3(
            target.position.x + offsetX,
            target.position.y + offsetY,
            -10f
        );
    }
}


