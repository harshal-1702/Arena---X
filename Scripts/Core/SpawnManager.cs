using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public List<SpawnPoint> spawnPoints = new();
    public GameObject playerPrefab;
    public GameObject aiPlayerPrefab;
    public int playersPerTeam = 5;
    public Team humanTeam = Team.Red;
    public bool spawnHumanPlayer = true;

    void Start()
    {
        int redBots = playersPerTeam;
        int blueBots = playersPerTeam;

        if (spawnHumanPlayer)
        {
            SpawnPlayer(humanTeam, false);

            if (humanTeam == Team.Red)
                redBots = Mathf.Max(0, playersPerTeam - 1);
            else
                blueBots = Mathf.Max(0, playersPerTeam - 1);
        }

        for (int i = 0; i < redBots; i++)
            SpawnPlayer(Team.Red, true);

        for (int i = 0; i < blueBots; i++)
            SpawnPlayer(Team.Blue, true);
    }

    public void SpawnPlayer(Team team)
    {
        SpawnPlayer(team, true);
    }

    public void SpawnPlayer(Team team, bool isBot)
    {
        SpawnPlayer(team, isBot, ResolvePrefab(isBot));
    }

    public void SpawnPlayer(Team team, bool isBot, GameObject prefab)
    {
        SpawnPoint sp = GetSpawnPoint(team);
        if (!sp || !prefab)
            return;

        GameObject player = Instantiate(prefab, sp.transform.position, sp.transform.rotation);
        ConfigureSpawnedPlayer(player, team, isBot, prefab);
    }

    SpawnPoint GetSpawnPoint(Team team)
    {
        if (spawnPoints == null || spawnPoints.Count == 0)
            return null;

        List<SpawnPoint> valid = spawnPoints.FindAll(s => s != null && s.team == team);
        if (valid.Count == 0)
            return null;

        return valid[Random.Range(0, valid.Count)];
    }

    void ConfigureSpawnedPlayer(GameObject player, Team team, bool isBot, GameObject prefab)
    {
        if (!player)
            return;

        TeamMember teamMember = player.GetComponent<TeamMember>();
        if (!teamMember)
            teamMember = player.AddComponent<TeamMember>();

        teamMember.team = team;
        teamMember.respawnOnDeath = true;
        teamMember.isBot = isBot;
        teamMember.spawnPrefab = prefab;

        PlayerInput playerInput = player.GetComponentInChildren<PlayerInput>(true);
        if (playerInput)
            playerInput.enabled = !isBot;

        CharacterInput characterInput = player.GetComponentInChildren<CharacterInput>(true);
        if (characterInput)
            characterInput.enabled = !isBot;

        AllyAI allyAI = player.GetComponent<AllyAI>();
        if (!allyAI)
            allyAI = player.GetComponentInChildren<AllyAI>(true);

        if (allyAI)
            allyAI.enabled = isBot;

        if (!isBot)
        {
            CameraFollow cameraFollow = FindObjectOfType<CameraFollow>();
            if (cameraFollow)
                cameraFollow.target = player.transform;

            MiniMapFollow miniMapFollow = FindObjectOfType<MiniMapFollow>();
            if (miniMapFollow)
                miniMapFollow.target = player.transform;
        }

        TeamManager.Instance?.Register(player, team);
    }

    GameObject ResolvePrefab(bool isBot)
    {
        if (isBot && aiPlayerPrefab)
            return aiPlayerPrefab;

        if (playerPrefab)
            return playerPrefab;

        if (CharacterSelectManager.Instance && CharacterSelectManager.Instance.selectedCharacter)
            return CharacterSelectManager.Instance.selectedCharacter.prefab;

        return null;
    }
}
