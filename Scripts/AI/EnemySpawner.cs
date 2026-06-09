using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject bossPrefab;
    public Transform[] spawnPoints;

    public void SpawnWave(int wave)
    {
        int count = Mathf.Min(GameDifficultyManager.Instance.maxEnemies, wave);
        WaveManager.Instance.enemiesAlive = count;

        for (int i = 0; i < count; i++)
        {
            Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Instantiate(enemyPrefab, sp.position, sp.rotation);
        }
    }

    public void SpawnBoss()
    {
        WaveManager.Instance.enemiesAlive = 1;
        Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(bossPrefab, sp.position, sp.rotation);
    }
}
