using UnityEngine;

public class ZombieSound : MonoBehaviour
{
    public Transform player;
    public AudioClip zombieSound;
    public float soundTriggerDistance = 15f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = zombieSound;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.minDistance = 1f;
        audioSource.maxDistance = soundTriggerDistance + 10f;
    }

    void Update()
    {
        if (player == null || zombieSound == null) return;

        float distance = Vector3.Distance(player.position, transform.position);
        Debug.Log($"{gameObject.name} distance to player: {distance}");

        if (distance <= soundTriggerDistance)
        {
            if (!audioSource.isPlaying)
            {
                Debug.Log($"{gameObject.name} started groaning");
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource.isPlaying)
            {
                Debug.Log($"{gameObject.name} stopped groaning");
                audioSource.Stop();
            }
        }
    }
}
