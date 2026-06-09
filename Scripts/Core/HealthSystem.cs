using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public int maxHealth = 100000;
    public TeamMember teamMember;

    int currentHealth;
    bool deathHandled;
    bool hasLastDamagingTeam;
    Team lastDamagingTeam;

    public ShieldSystem shield;

    public int CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0;

    public event Action Died;

    void Start()
    {
        if (!teamMember)
            teamMember = GetComponent<TeamMember>();

        currentHealth = maxHealth;
    }

    public void TakeDamage(int dmg)
    {
        ApplyDamage(dmg, false, Team.Red);
    }

    public void TakeDamage(int dmg, Team sourceTeam)
    {
        ApplyDamage(dmg, true, sourceTeam);
    }

    void ApplyDamage(int dmg, bool trackTeam, Team sourceTeam)
    {
        if (IsDead)
            return;

        if (shield != null && shield.AbsorbDamage(dmg))
            return;

        if (trackTeam)
        {
            hasLastDamagingTeam = true;
            lastDamagingTeam = sourceTeam;
        }

        currentHealth -= dmg;

        if (currentHealth <= 0)
            Die();
    }

    public void SetMaxHealth(int value, bool healToFull = true)
    {
        maxHealth = Mathf.Max(1, value);
        currentHealth = healToFull ? maxHealth : Mathf.Clamp(currentHealth, 0, maxHealth);
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead)
            return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
    }

    void Die()
    {
        if (deathHandled)
            return;

        deathHandled = true;

        if (hasLastDamagingTeam)
            FindObjectOfType<GameScore>()?.AddKill(lastDamagingTeam);

        Died?.Invoke();

        if (teamMember && teamMember.respawnOnDeath && RespawnManager.Instance)
            RespawnManager.Instance.Respawn(gameObject, teamMember.team);

        Destroy(gameObject);
    }
}
