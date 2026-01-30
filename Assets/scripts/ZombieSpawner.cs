using System.Collections;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public int zombiesPerWave = 12;
    public float timeBetweenWaves = 5f;
    public Vector3 spawnAreaMin;
    public Vector3 spawnAreaMax;

    private bool playerIsAlive = true;

    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves()
    {
        while (playerIsAlive)
        {
            yield return new WaitForSeconds(timeBetweenWaves);
            SpawnWave();
        }
    }

    void SpawnWave()
    {
        for (int i = 0; i < zombiesPerWave; i++)
        {
            Vector3 spawnPos = new Vector3(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                0,
                Random.Range(spawnAreaMin.z, spawnAreaMax.z)
            );

            Instantiate(zombiePrefab, spawnPos, Quaternion.identity);
        }
    }

    public void StopSpawning()
    {
        playerIsAlive = false;
    }
}
