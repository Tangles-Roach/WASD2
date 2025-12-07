using UnityEngine;
using System.Collections;

public class EnemyWaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public Transform player;

    public int enemiesPerWave = 5;
    public float timeBetweenSpawns = 0.5f;
    public float timeBetweenWaves = 5f;

    private int currentWave = 0;
    private bool spawning = false;

    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves()
    {
        yield return new WaitForSeconds(2f); // small delay before first wave

        while (true)
        {
            currentWave++;
            Debug.Log("Spawning wave " + currentWave);
            spawning = true;

            for (int i = 0; i < enemiesPerWave; i++)
            {
                SpawnEnemy();
                yield return new WaitForSeconds(timeBetweenSpawns);
            }

            spawning = false;

            // Wait before next wave
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0) return;

        // pick a random spawn point
        Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject enemyObj = Instantiate(
            enemyPrefab,
            spawn.position,
            spawn.rotation
        );

        // tell the enemy who to chase
        ChasingEnemy chaser = enemyObj.GetComponent<ChasingEnemy>();
        if (chaser != null && player != null)
        {
            chaser.target = player;
        }
    }
}