using UnityEngine;
using UnityEngine.UI;

public class ScoreboardUI : MonoBehaviour
{
    public GameScore gameScore;

    public Text redKillsText;
    public Text blueKillsText;
    public Text redScoreText;
    public Text blueScoreText;

    void Start()
    {
        if (!gameScore)
            gameScore = FindObjectOfType<GameScore>();

        UpdateUI();
    }

    void Update()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        if (!gameScore)
            return;

        if (redKillsText)
            redKillsText.text = "Red Kills: " + gameScore.redKills;

        if (blueKillsText)
            blueKillsText.text = "Blue Kills: " + gameScore.blueKills;

        if (redScoreText)
            redScoreText.text = "Red Score: " + gameScore.redScore;

        if (blueScoreText)
            blueScoreText.text = "Blue Score: " + gameScore.blueScore;
    }
}
