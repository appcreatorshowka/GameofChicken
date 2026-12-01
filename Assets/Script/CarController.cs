
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    public float topSpeed = 12f;
    public float acceleration = 30f;
    public float brakeRate = 0.93f;
    public float bounceSpeed = 4f;
    public float bounceRate = 0.90f;
    public float flySpeed = 12f;

    public GameManager gameManager;

    float speed = 0f;
    bool accelerating = false, braking = false;
    bool hasAccelerated = false, hasBraked = false, bouncing = false;
    Rigidbody2D rb;

    void Start()
    {
        Application.targetFrameRate = 60;
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = false;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Update()
    {
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame && !hasAccelerated) StartAcceleration();
            if (Mouse.current.rightButton.wasPressedThisFrame && !hasBraked && hasAccelerated) StartBraking();
        }

        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;
            Vector2 pos = touch.position.ReadValue();

            if (touch.press.wasPressedThisFrame)
            {
                if (pos.x < Screen.width / 2 && !hasAccelerated) StartAcceleration();
                else if (pos.x >= Screen.width / 2 && !hasBraked && hasAccelerated) StartBraking();
            }
        }
    }

    void StartAcceleration()
    {
        hasAccelerated = true;
        accelerating = true;
    }

    void StartBraking()
    {
        hasBraked = true;
        accelerating = false;
        braking = true;
        gameManager.StartBraking();
    }

    void FixedUpdate()
    {
        if (bouncing) return;

        if (accelerating)
        {
            speed += acceleration * Time.fixedDeltaTime;
            if (speed >= topSpeed) { speed = topSpeed; accelerating = false; }
        }

        if (braking)
        {
            speed *= brakeRate;
            if (speed < 0.1f) { speed = 0; braking = false; }
        }

        rb.linearVelocity = new Vector2(speed, 0);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Car")) return;

        bouncing = true;
        accelerating = false;
        braking = false;
        gameManager.HitCar();
        rb.linearVelocity = new Vector2(-flySpeed, flySpeed);
        rb.angularVelocity = 360f;
    }
}
