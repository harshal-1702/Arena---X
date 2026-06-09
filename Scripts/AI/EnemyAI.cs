using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public int baseHealth = 5000;
    public int baseDamage = 500;
    public float attackRange = 2f;
    public float attackCooldown = 1f;

    int health;
    int damage;
    NavMeshAgent agent;
    BattleManager battleManager;
    float nextAttackTime;
    HealthSystem healthSystem;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        healthSystem = GetComponent<HealthSystem>();

        if (!player)
        {
            PlayerController playerController = FindObjectOfType<PlayerController>();
            if (playerController)
                player = playerController.transform;
        }
    }

    void Start()
    {
        battleManager = FindObjectOfType<BattleManager>();

        GameDifficultyManager difficulty = GameDifficultyManager.Instance;
        if (difficulty != null)
        {
            health = Mathf.RoundToInt(baseHealth * difficulty.enemyHealthMultiplier);
            damage = Mathf.RoundToInt(baseDamage * difficulty.enemyDamageMultiplier);
            agent.speed *= difficulty.enemySpeedMultiplier;
        }
        else
        {
            health = baseHealth;
            damage = baseDamage;
        }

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

        if (battleManager && !battleManager.BattleStarted)
        {
            if (agent && agent.hasPath)
                agent.ResetPath();

            return;
        }

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > attackRange)
        {
            if (agent && agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }
        }
        else
        {
            if (agent && agent.isOnNavMesh)
                agent.isStopped = true;

            Attack();
        }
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

        Health h = player.GetComponent<Health>();
        if (!h)
            h = player.GetComponentInParent<Health>();
        if (h)
            h.TakeDamage(damage);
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
