using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    public TMP_InputField playerNameInput;
    public Button loginButton;

    void Start()
    {
        loginButton.onClick.AddListener(OnLogin);
    }

    void OnLogin()
    {
        string playerName = playerNameInput.text;

        if (!string.IsNullOrEmpty(playerName))
        {
            PlayerPrefs.SetString("PlayerName", playerName); // Store locally for use in leaderboard
            Debug.Log("Player Logged in as: " + playerName);

            // TODO: Send to SQL leaderboard later
            // Example: LeaderboardManager.Instance.AddNewPlayer(playerName);

            SceneManager.LoadScene("MainMenu"); // Go to your main menu
        }
        else
        {
            Debug.LogWarning("Player name is empty.");
        }
    }
}
