using UnityEngine;
using UnityEngine.SceneManagement;  

public class MenuSound : MonoBehaviour
{
    public AudioClip menuSound;  // sound when menu comes

    private AudioSource audioSource;

    void Start()
    {
        // Get the AudioSource component 
        audioSource = GetComponent<AudioSource>();

        if (menuSound != null && audioSource != null)
        {
            // Play the menu sound when the main menu appears
            audioSource.PlayOneShot(menuSound);
            Debug.Log("Menu sound started.");
        }
        else
        {
            Debug.LogError("Menu sound or AudioSource is not set!");
        }

       
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // new sence ek load unm
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Scene Loaded: " + scene.name);
        if (scene.name == "Level1" && audioSource.isPlaying)
        {
            // lv 1 sence ek awm audio ek nawthinw
            audioSource.Stop();
            Debug.Log("Menu sound stopped.");
        }
    }

    
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
