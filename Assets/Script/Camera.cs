
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target; // 追従する対象のTransform

    [Header("Camera Offset")] // カメラのオフセット
    [SerializeField] float offsetX = 2f; // X方向のカメラ位置を固定
    [SerializeField] float offsetY = 1f; // Y方向のカメラ位置を固定

    // Y方向のカメラ位置を固定
    float fixedY;

    void Start()
    {
        fixedY = transform.position.y; // カメラの初期Y位置を固定
    }

    void LateUpdate()
    {
        if (target == null) return; // 追従対象が存在しない場合は処理を終了

        transform.position = new Vector3( // カメラの位置を更新
            target.position.x + offsetX, // X方向の位置を追従対象に合わせて更新
            fixedY, // Y方向の位置は固定
            -10f // Z方向の位置は固定
        );
    }
}


