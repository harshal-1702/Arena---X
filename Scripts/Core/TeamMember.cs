using UnityEngine;

public class TeamMember : MonoBehaviour
{
    public Team team = Team.Red;
    public bool respawnOnDeath = true;
    public bool isBot;
    public GameObject spawnPrefab;

    void OnEnable()
    {
        TeamManager.Instance?.Register(gameObject, team);
    }

    void Start()
    {
        TeamManager.Instance?.Register(gameObject, team);
    }

    void OnDestroy()
    {
        TeamManager.Instance?.Unregister(gameObject);
    }
}
