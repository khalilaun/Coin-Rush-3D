using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text resultText;

    void Start()
    {
        resultText.gameObject.SetActive(false);
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;

        if (gm == null) return;

        scoreText.text = "Coins: " +
            gm.coinsCollected + " / " + gm.totalCoins;

        timerText.text = "Time: " +
            Mathf.CeilToInt(gm.timeRemaining);

        timerText.color = gm.timeRemaining <= 15
            ? Color.red : Color.white;

        if (gm.gameOver)
        {
            resultText.gameObject.SetActive(true);

            if (gm.playerWon)
            {
                resultText.text = "YOU WIN!\n<size=45>Press R to Restart</size>";
                resultText.color = Color.green;
            }
            else
            {
                resultText.text = "GAME OVER!\n<size=45>Press R to Restart</size>";
                resultText.color = Color.red;
            }

            if (Keyboard.current != null &&
                Keyboard.current.rKey.wasPressedThisFrame)
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().name);
            }
        }
    }
}