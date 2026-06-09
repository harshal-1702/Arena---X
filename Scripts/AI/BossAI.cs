using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class BossAI : MonoBehaviour
{
    public int health = 50000;
    public int damage = 3000;
    public float attackRange = 3f;
    public float attackCooldown = 1f;

    NavMeshAgent agent;
    Transform player;
    float nextAttackTime;
    HealthSystem healthSystem;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        healthSystem = GetComponent<HealthSystem>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject)
            player = playerObject.transform;
        else
        {
            PlayerController playerController = FindObjectOfType<PlayerController>();
            if (playerController)
                player = playerController.transform;
        }

        int level = GameDifficultyManager.Instance ? GameDifficultyManager.Instance.playerLevel : 1;
        health += level * 2000;
        damage += level * 200;

        if (healthSystem)
        {
            healthSystem.SetMaxHealth(health);
            healthSystem.Died += HandleDeath;
        }
    }

    void Update()
    {
        if (!player)
            return;

        if (agent.isOnNavMesh)
            agent.SetDestination(player.position);

        if (Vector3.Distance(transform.position, player.position) < attackRange)
            Attack();
    }

    void Attack()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        HealthSystem healthTarget = player.GetComponent<HealthSystem>();
        if (!healthTarget)
            healthTarget = player.GetComponentInParent<HealthSystem>();

        if (healthTarget)
        {
            healthTarget.TakeDamage(damage);
            return;
        }

        Health fallbackHealth = player.GetComponent<Health>();
        if (!fallbackHealth)
            fallbackHealth = player.GetComponentInParent<Health>();

        if (fallbackHealth)
            fallbackHealth.TakeDamage(damage);
    }

    public void TakeDamage(int dmg)
    {
        if (healthSystem)
        {
            healthSystem.TakeDamage(dmg);
            return;
        }

        health -= dmg;
        if (health <= 0)
            HandleDeath();
    }

    void HandleDeath()
    {
        WaveManager.Instance?.EnemyKilled();
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (healthSystem)
            healthSystem.Died -= HandleDeath;
    }
}
