using UnityEngine;

public class PlayerProgress : MonoBehaviour
{
    public int level = 1;
    public int xp;
    public int xpNext = 100;

    public void AddXP(int amt)
    {
        xp += amt;

        if (xp >= xpNext)
        {
            level++;
            xp = 0;
            xpNext += 50;

            GameDifficultyManager.Instance.UpdateDifficulty(level);
        }
    }
}
