using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    public int currentWave = 1;
    public int enemiesAlive;

    public EnemySpawner spawner;

    void Awake() => Instance = this;

    void Start() => StartWave();

    public void StartWave()
    {
        if (currentWave % 5 == 0)
            spawner.SpawnBoss();
        else
            spawner.SpawnWave(currentWave);
    }

    public void EnemyKilled()
    {
        enemiesAlive--;
        if (enemiesAlive <= 0)
            NextWave();
    }

    void NextWave()
    {
        FindObjectOfType<PlayerProgress>()?.AddXP(currentWave * 20);
        currentWave++;
        Invoke(nameof(StartWave), 3f);
    }
}
