using UnityEngine;

public class GameDifficultyManager : MonoBehaviour
{
    public static GameDifficultyManager Instance;

    public int playerLevel = 1;

    public int maxEnemies = 2;
    public float enemyHealthMultiplier = 0.5f;
    public float enemyDamageMultiplier = 0.5f;
    public float enemySpeedMultiplier = 0.8f;

    void Awake() => Instance = this;

    public void UpdateDifficulty(int level)
    {
        playerLevel = level;

        if (level <= 5)
        {
            maxEnemies = 2;
            enemyHealthMultiplier = 0.5f;
            enemyDamageMultiplier = 0.5f;
        }
        else if (level <= 15)
        {
            maxEnemies = 3;
            enemyHealthMultiplier = 0.8f;
            enemyDamageMultiplier = 0.8f;
        }
        else
        {
            maxEnemies = 5;
            enemyHealthMultiplier = 1.2f;
            enemyDamageMultiplier = 1.2f;
        }
    }
}
