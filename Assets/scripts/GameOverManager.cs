using UnityEngine;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public TextMeshProUGUI killCountText;
    public TextMeshProUGUI timeAliveText;
    public TextMeshProUGUI gameOverText;

    private float timeAlive = 0f;
    private int killCount = 0;
    private bool isDead = false;

    void Start()
    {
        killCountText.gameObject.SetActive(false);
        timeAliveText.gameObject.SetActive(false);
        gameOverText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!isDead)
            timeAlive += Time.deltaTime;
    }

    public void AddKill()
    {
        killCount++;
    }

    public void PlayerDied()
    {
        isDead = true;

        killCountText.text = "Kills: " + killCount;
        timeAliveText.text = "Time Alive: " + Mathf.FloorToInt(timeAlive) + "s";
        gameOverText.text = "GAME OVER";

        killCountText.gameObject.SetActive(true);
        timeAliveText.gameObject.SetActive(true);
        gameOverText.gameObject.SetActive(true);

        Time.timeScale = 0f;
    }
}

