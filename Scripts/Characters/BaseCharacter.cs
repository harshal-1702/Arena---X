using UnityEngine;

public class BaseCharacter : MonoBehaviour
{
    public CharacterData data;

    Health hp;
    HealthSystem healthSystem;
    PlayerController player;
    Gun gun;
    LegendaryGun legendaryGun;

    void Start()
    {
        if (!data)
            return;

        hp = GetComponent<Health>();
        healthSystem = GetComponent<HealthSystem>();
        player = GetComponent<PlayerController>();
        gun = GetComponentInChildren<Gun>();
        legendaryGun = GetComponentInChildren<LegendaryGun>();

        if (hp)
            hp.SetMaxHealth(data.health);

        if (healthSystem)
            healthSystem.SetMaxHealth(data.health);

        if (player)
            player.speed = data.speed;

        if (gun)
            gun.damage = data.damage > 0 ? data.damage : data.attack;

        if (legendaryGun)
            legendaryGun.damage = Mathf.Max(data.damage + 15, data.attack);
    }
}
