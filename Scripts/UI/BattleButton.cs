using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleButton : MonoBehaviour
{
    public void StartBattle()
    {
        SceneManager.LoadScene("GameScene");
    }
}
