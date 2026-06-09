using UnityEngine;

public class GameScore : MonoBehaviour
{
    public int redScore;
    public int blueScore;
    public int redKills;
    public int blueKills;

    public void AddScore(Team team)
    {
        if (team == Team.Red)
            redScore++;
        else
            blueScore++;
    }

    public void AddKill(Team team)
    {
        if (team == Team.Red)
            redKills++;
        else
            blueKills++;
    }
}
