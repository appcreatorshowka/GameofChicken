
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Rigidbody2D playerRb; // プレイヤーのRigidbody2Dコンポーネント
    [SerializeField] Transform carTransform; // 車のTransformコンポーネント
    [SerializeField] Image collisionImage;      // Image(1)：車との衝突後、エリア接触
    [SerializeField] Image image2;
    [SerializeField] Image image3;
    [SerializeField] Image image4;

    [SerializeField] float shortDistance = 10f;
    [SerializeField] float middleDistance = 20f;

    [SerializeField] Camera mainCamera; // メインカメラの参照
    [SerializeField] TMP_Text scoreText2; // Image(2)のCanvas内のScore
    [SerializeField] TMP_Text scoreText3; // Image(3)のCanvas内のScore
    [SerializeField] TMP_Text scoreText4; // Image(4)のCanvas内のScore

    [Header("Settings")]
    [SerializeField] float stopSpeed = 0.1f; // 停止とみなす速度の閾値

    bool gameEnded = false; // ゲームが終了したかどうかのフラグ
    bool hitCar = false; // 車に衝突したかどうかのフラグ
    bool braking = false; // 減速中かどうかのフラグ
    void Start()
    {
        Time.timeScale = 1f;

        // ゲーム開始時は4つの画像をすべて非表示にする
        image2.gameObject.SetActive(false);
        image3.gameObject.SetActive(false);
        image4.gameObject.SetActive(false);

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void Update()
    {
        if (gameEnded) return; // ゲームが終了している場合は処理を中断

        if (braking && // 減速中であり、プレイヤーの速度が停止速度未満の場合
            Mathf.Abs(playerRb.linearVelocity.x) < stopSpeed) // プレイヤーの速度が停止速度未満の場合

            GameOver();
    }

    public void HitCar()
    {
        if (hitCar) return;

        hitCar = true;
    }

    public void ShowImage()
    {
        if (gameEnded) return;

        gameEnded = true;
        collisionImage.gameObject.SetActive(true);

        Time.timeScale = 0f;
    }

    public void StartBraking()
    {
        braking = true; // 減速中フラグを設定
    }

    void GameOver()
    {
        if (gameEnded) return;

        gameEnded = true;

        // PlayerとCarの距離を計算
        float distance = Mathf.Abs(
            playerRb.position.x - carTransform.position.x
        );

        // 3つのCanvasすべてに距離を表示
        string distanceText = distance.ToString("F1") + " m";

        scoreText2.text = distanceText;
        scoreText3.text = distanceText;
        scoreText4.text = distanceText;

        // 距離によって表示画像を分ける
        if (distance < shortDistance)
            image2.gameObject.SetActive(true);
        else if (distance < middleDistance)
            image3.gameObject.SetActive(true);
        else
            image4.gameObject.SetActive(true);

        Time.timeScale = 0f;
    }
    public void ReturnToGame()
    {
        Time.timeScale = 1f; // ゲームを再開するために時間のスケールを元に戻す
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // 現在のシーンを再読み込みしてゲームをリセット
    }
}