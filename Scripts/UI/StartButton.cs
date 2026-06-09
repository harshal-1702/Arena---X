using UnityEngine;

public class StartButton : MonoBehaviour
{
    public BattleManager battleManager;
    public GameObject hideOnStart;

    public void StartGame()
    {
        StartBattle();
    }

    public void StartBattle()
    {
        if (!battleManager)
            battleManager = FindObjectOfType<BattleManager>();

        if (battleManager)
            battleManager.StartBattle();

        if (!hideOnStart)
            hideOnStart = gameObject;

        hideOnStart.SetActive(false);
    }
}
