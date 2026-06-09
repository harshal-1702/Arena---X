using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public bool battleStarted;
    public GameObject startUI;
    public bool lockCursorDuringBattle = true;

    public bool BattleStarted => battleStarted;

    void Start()
    {
        ApplyState();
    }

    public void StartBattle()
    {
        if (battleStarted)
            return;

        battleStarted = true;
        ApplyState();
    }

    public void EndBattle()
    {
        if (!battleStarted)
            return;

        battleStarted = false;
        ApplyState();
    }

    void ApplyState()
    {
        Time.timeScale = 1f;

        if (startUI)
            startUI.SetActive(false);

        if (!battleStarted && startUI)
            startUI.SetActive(true);

        if (!lockCursorDuringBattle)
            return;

        Cursor.visible = !battleStarted;
        Cursor.lockState = battleStarted ? CursorLockMode.Locked : CursorLockMode.None;
    }
}
