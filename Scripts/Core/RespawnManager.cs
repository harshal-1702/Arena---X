using System.Collections;
using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance;

    public SpawnManager spawnManager;
    public float respawnDelay = 5f;

    void Awake()
    {
        Instance = this;
    }

    public void Respawn(GameObject player, Team team)
    {
        TeamMember teamMember = player ? player.GetComponent<TeamMember>() : null;
        bool isBot = teamMember && teamMember.isBot;
        GameObject prefab = teamMember ? teamMember.spawnPrefab : null;
        StartCoroutine(RespawnDelay(team, isBot, prefab));
    }

    IEnumerator RespawnDelay(Team team, bool isBot, GameObject prefab)
    {
        yield return new WaitForSeconds(respawnDelay);
        if (spawnManager)
            spawnManager.SpawnPlayer(team, isBot, prefab ? prefab : (isBot ? spawnManager.aiPlayerPrefab : spawnManager.playerPrefab));
    }
}
