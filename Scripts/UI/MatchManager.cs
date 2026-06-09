using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MatchManager : MonoBehaviour
{
    public static MatchManager Instance;

    public float matchTime = 300f;
    float currentTime;
    bool matchEnded;

    public Text timerText;
    public GameObject winPanel;
    public Text winText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentTime = matchTime;

        if (winPanel)
            winPanel.SetActive(false);

        Time.timeScale = 1f;
        UpdateTimerUI();
    }

    void Update()
    {
        if (matchEnded)
            return;

        currentTime -= Time.deltaTime;
        UpdateTimerUI();

        if (currentTime <= 0f)
            EndMatch();
    }

    void UpdateTimerUI()
    {
        if (!timerText)
            return;

        int minutes = Mathf.FloorToInt(Mathf.Max(currentTime, 0f) / 60f);
        int seconds = Mathf.FloorToInt(Mathf.Max(currentTime, 0f) % 60f);
        timerText.text = minutes + ":" + seconds.ToString("00");
    }

    public void EndMatch()
    {
        if (matchEnded)
            return;

        matchEnded = true;
        currentTime = 0f;
        Time.timeScale = 0f;

        GameScore score = FindObjectOfType<GameScore>();
        string result = "DRAW";

        if (score != null)
        {
            if (score.redKills > score.blueKills)
                result = "RED TEAM WINS";
            else if (score.blueKills > score.redKills)
                result = "BLUE TEAM WINS";
            else if (score.redScore > score.blueScore)
                result = "RED TEAM WINS";
            else if (score.blueScore > score.redScore)
                result = "BLUE TEAM WINS";
        }

        if (winPanel)
            winPanel.SetActive(true);
        if (winText)
            winText.text = result;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
