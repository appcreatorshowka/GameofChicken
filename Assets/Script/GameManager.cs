
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Rigidbody2D playerRb;
    [SerializeField] Image gameOverImage;
    [SerializeField] Camera mainCamera;

    [Header("Settings")]
    [SerializeField] float stopSpeed = 0.1f;

    bool gameEnded = false;
    bool hitCar = false;
    bool braking = false;

    void Start()
    {
        Time.timeScale = 1f;
        gameOverImage.gameObject.SetActive(false);
        if (mainCamera == null) mainCamera = Camera.main;
    }

    void Update()
    {
        if (gameEnded) return;

        if (braking && Mathf.Abs(playerRb.linearVelocity.x) < stopSpeed)
            GameOver();
    }

    public void HitCar()
    {
        if (hitCar) return;
        hitCar = true;
        Invoke(nameof(GameOver), 2f);
    }

    public void StartBraking()
    {
        braking = true;
    }

    void GameOver()
    {
        if (gameEnded) return;
        gameEnded = true;
        gameOverImage.gameObject.SetActive(true);
        Time.timeScale = 0f;
    }
}

