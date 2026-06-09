using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AllyAI : MonoBehaviour
{
    public Transform player;
    public float attackRange = 2.5f;
    public float attackCooldown = 0.9f;
    public int damage = 500;

    NavMeshAgent agent;
    TeamMember teamMember;
    float nextAttackTime;
    CapturePoint[] capturePoints;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        teamMember = GetComponent<TeamMember>();
        capturePoints = FindObjectsOfType<CapturePoint>();

        if (!player)
        {
            PlayerController playerController = FindObjectOfType<PlayerController>();
            if (playerController)
                player = playerController.transform;
        }
    }

    void Update()
    {
        if (!agent || !agent.isOnNavMesh)
            return;

        GameObject enemy = FindClosestEnemy();
        if (enemy)
        {
            agent.SetDestination(enemy.transform.position);
            TryAttack(enemy);
            return;
        }

        CapturePoint point = FindPriorityCapturePoint();
        if (point)
        {
            agent.SetDestination(point.transform.position);
            return;
        }

        if (player)
            agent.SetDestination(player.position);
    }

    GameObject FindClosestEnemy()
    {
        if (teamMember && TeamManager.Instance)
        {
            GameObject best = null;
            float bestDistance = float.MaxValue;

            foreach (GameObject candidate in TeamManager.Instance.GetEnemies(teamMember.team))
            {
                if (!candidate || candidate == gameObject)
                    continue;

                float distance = Vector3.Distance(transform.position, candidate.transform.position);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }

            if (best)
                return best;
        }

        EnemyAI fallbackEnemy = FindObjectOfType<EnemyAI>();
        return fallbackEnemy ? fallbackEnemy.gameObject : null;
    }

    CapturePoint FindPriorityCapturePoint()
    {
        if (capturePoints == null || capturePoints.Length == 0 || !teamMember)
            return null;

        CapturePoint best = null;
        float bestDistance = float.MaxValue;

        foreach (CapturePoint point in capturePoints)
        {
            if (!point || point.owner == teamMember.team)
                continue;

            float distance = Vector3.Distance(transform.position, point.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = point;
            }
        }

        return best;
    }

    void TryAttack(GameObject enemy)
    {
        if (!enemy || Time.time < nextAttackTime)
            return;

        if (Vector3.Distance(transform.position, enemy.transform.position) > attackRange)
            return;

        nextAttackTime = Time.time + attackCooldown;

        HealthSystem healthSystem = enemy.GetComponent<HealthSystem>();
        if (!healthSystem)
            healthSystem = enemy.GetComponentInParent<HealthSystem>();

        if (healthSystem)
        {
            if (teamMember)
                healthSystem.TakeDamage(damage, teamMember.team);
            else
                healthSystem.TakeDamage(damage);
            return;
        }

        EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();
        if (!enemyAI)
            enemyAI = enemy.GetComponentInParent<EnemyAI>();

        if (enemyAI)
        {
            enemyAI.TakeDamage(damage);
            return;
        }

        Health health = enemy.GetComponent<Health>();
        if (!health)
            health = enemy.GetComponentInParent<Health>();

        if (health)
            health.TakeDamage(damage);
    }
}
