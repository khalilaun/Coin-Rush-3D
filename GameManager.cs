using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int totalCoins = 10;
    public int coinsCollected = 0;
    public float timeRemaining = 120f;

    public bool gameOver = false;
    public bool playerWon = false;

    public AudioClip coinSound;
    public AudioClip hazardSound;

    private AudioSource audioSource;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (gameOver)
        {
            if (Keyboard.current != null &&
                Keyboard.current.rKey.wasPressedThisFrame)
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().name);
            }

            return;
        }

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            EndGame(false);
        }
    }

    public void CollectCoin()
    {
        if (gameOver) return;

        coinsCollected++;

        if (audioSource != null && coinSound != null)
            audioSource.PlayOneShot(coinSound);

        if (coinsCollected >= totalCoins)
        {
            EndGame(true);
        }
    }

    public void LoseTime(float amount)
    {
        if (gameOver) return;

        timeRemaining = Mathf.Max(0, timeRemaining - amount);

        if (audioSource != null && hazardSound != null)
            audioSource.PlayOneShot(hazardSound);

        if (timeRemaining <= 0)
        {
            EndGame(false);
        }
    }

    void EndGame(bool won)
    {
        gameOver = true;
        playerWon = won;

        PlayerMovement player =
            FindFirstObjectByType<PlayerMovement>();

        if (player != null)
            player.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        Debug.Log(won ? "You Win!" : "Game Over!");
    }
}