
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    public float topSpeed = 12f; // 最高速度
    public float acceleration = 30f; // 加速度
    public float brakeRate = 0.93f; // 減速率
    public float flySpeed = 12f; // 衝突時の飛び出し速度

    public GameManager gameManager;

    float speed = 0f; // 現在の速度
    bool accelerating = false, braking = false; // 加速中か減速中か
    bool hasAccelerated = false, hasBraked = false, bouncing = false; // 加速済みか減速済みかバウンド中か
    Rigidbody2D rb; // Rigidbody2Dコンポーネントの参照
    private Animator animator; // Animatorコンポーネントの参照

    void Start()
    {
        Application.targetFrameRate = 60; // 目標フレームレートを60FPSに設定
        rb = GetComponent<Rigidbody2D>(); // Rigidbody2Dコンポーネントを取得
        rb.gravityScale = 0; // 重力を無効化
        rb.freezeRotation = false; // 回転を有効化
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // 衝突検出モードを連続に設定
    }

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.enabled = false;
    }

    void Update()
    {
        if (Mouse.current != null) // マウス入力が存在する場合
        {
            if (Mouse.current.leftButton.wasPressedThisFrame && !hasAccelerated) StartAcceleration(); // 左クリックで加速開始
            else
                if (Mouse.current.rightButton.wasPressedThisFrame && !hasBraked && hasAccelerated) StartBraking(); // 右クリックで減速開始
        }

        if (Touchscreen.current != null) // タッチ入力が存在する場合
        {
            var touch = Touchscreen.current.primaryTouch; // 主要なタッチ入力を取得
            Vector2 pos = touch.position.ReadValue(); // タッチ位置を取得

            if (touch.press.wasPressedThisFrame) // タッチ開始時の処理
            {
                if (pos.x < Screen.width / 2 && !hasAccelerated) StartAcceleration(); // 画面左半分で加速開始
                else if (pos.x >= Screen.width / 2 && !hasBraked && hasAccelerated) StartBraking(); // 画面右半分で減速開始
            }
        }
    }

    void StartAcceleration()
    {
        hasAccelerated = true;
        accelerating = true;

        animator.enabled = true; // アニメーション開始
    }

    void StartBraking()
    {
        hasBraked = true; // 減速済みに設定
        accelerating = false; // 加速中を解除
        braking = true; // 減速中に設定
        gameManager.StartBraking(); // GameManagerに減速開始を通知
    }

    void FixedUpdate()
    {
        if (bouncing) return; // バウンド中は速度更新をスキップ

        if (accelerating) // 加速中の場合
        {
            speed += acceleration * Time.fixedDeltaTime; // 速度を加算
            if (speed >= topSpeed) { speed = topSpeed; accelerating = false; } // 最高速度に達したら加速終了
        }

        if (braking) // 減速中の場合
        {
            speed *= brakeRate; // 減速率を適用
            if (speed < 0.1f) { speed = 0; braking = false; } // 速度が0.1未満になったら減速終了
        }

        rb.linearVelocity = new Vector2(speed, 0); // Rigidbody2Dの速度を更新
    }

    void OnCollisionEnter2D(Collision2D collision) // 衝突時の処理
    {
        if (!collision.gameObject.CompareTag("Car")) return; // 衝突対象がCarタグでない場合は処理を終了

        bouncing = true; // バウンド中に設定
        accelerating = false; // 加速中を解除
        braking = false; // 減速中を解除
        gameManager.HitCar(); // GameManagerに衝突を通知
        rb.linearVelocity = new Vector2(-flySpeed, flySpeed); // 衝突時の飛び出し速度を設定
        rb.angularVelocity = 360f; // 衝突時の回転速度を設定
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("GameOverArea"))
        {
            gameManager.ShowImage();
        }
    }

}
