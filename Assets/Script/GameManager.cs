
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Rigidbody2D playerRb; // プレイヤーのRigidbody2Dコンポーネント
    [SerializeField] Transform carTransform; // 車のTransformコンポーネント
    [SerializeField] Image gameOverImage; // ゲームオーバー時に表示する画像
    [SerializeField] Camera mainCamera; // メインカメラの参照
    [SerializeField] TMP_Text scoreText; // ゲームオーバー時に表示するスコアテキスト

    [Header("Settings")]
    [SerializeField] float stopSpeed = 0.1f; // 停止とみなす速度の閾値

    bool gameEnded = false; // ゲームが終了したかどうかのフラグ
    bool hitCar = false; // 車に衝突したかどうかのフラグ
    bool braking = false; // 減速中かどうかのフラグ

    void Start()
    {
        Time.timeScale = 1f; // ゲーム開始時に時間を通常速度に設定

        gameOverImage.gameObject.SetActive(false); // ゲームオーバー画像を非表示に設定

        if (mainCamera == null) // メインカメラが未設定の場合
            mainCamera = Camera.main; // メインカメラを取得
    }

    void Update()
    {
        if (gameEnded) return; // ゲームが終了している場合は処理を中断

        if (braking && // 減速中であり、プレイヤーの速度が停止速度未満の場合
            Mathf.Abs(playerRb.linearVelocity.x) < stopSpeed) // プレイヤーの速度が停止速度未満の場合
        {
            GameOver();
        }
    }

    public void HitCar()
    {
        if (hitCar) return; // すでに車に衝突している場合は処理を中断

        hitCar = true; // 車に衝突したことを記録

        Invoke(nameof(GameOver), 2f); // 2秒後にゲームオーバー処理を呼び出す
    }

    public void StartBraking() 
    {
        braking = true; // 減速中フラグを設定
    }

    void GameOver()
    {
        if (gameEnded) return; // すでにゲームが終了している場合は処理を中断

        gameEnded = true; // ゲーム終了フラグを設定

        // ゲームオーバー時の距離を表示
        if (hitCar)
        {
            scoreText.text = "測定不能"; // 衝突した場合は距離を測定できないため、"測定不能"と表示
        }
        else
        {
            float distance = Mathf.Abs( // プレイヤーと車の距離を計算
                playerRb.position.x - carTransform.position.x // プレイヤーの位置と車の位置の差を計算
            );

            scoreText.text = distance.ToString("F1") + " m"; // 距離を小数点1桁で表示
        }

        gameOverImage.gameObject.SetActive(true); // ゲームオーバー画像を表示

        Time.timeScale = 0f; // ゲームを停止
    }
}

