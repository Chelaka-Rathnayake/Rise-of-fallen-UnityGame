using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject leaderboardPanel; // Assign in Inspector
    public GameObject settingsPanel;    // Assign in Inspector

    public void StartGame()
    {
        SceneManager.LoadScene("fps1"); // Use the actual name of your game scene
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game"); // Useful for testing in editor
        Application.Quit();
    }

    public void ShowLeaderboard()
    {
        // Toggle or show placeholder panel for now
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(true);
        }
        else
        {
            Debug.Log("Leaderboard Coming Soon!");
        }
    }

    public void HideLeaderboard()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(false);
        }
    }

    public void ShowSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
        else
        {
            Debug.Log("Settings Coming Soon!");
        }
    }

    public void HideSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }
}
