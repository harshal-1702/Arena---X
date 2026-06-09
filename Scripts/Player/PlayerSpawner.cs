using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public CharacterData defaultCharacter;

    void Start()
    {
        CharacterData selected = ResolveCharacter();
        Transform point = spawnPoint ? spawnPoint : transform;

        if (selected != null && selected.prefab != null)
        {
            GameObject player = Instantiate(selected.prefab, point.position, point.rotation);
            ApplyCharacterData(player, selected);
        }
        else
        {
            Debug.LogError("No character selected!");
        }
    }

    CharacterData ResolveCharacter()
    {
        if (CharacterSelectManager.Instance && CharacterSelectManager.Instance.selectedCharacter)
            return CharacterSelectManager.Instance.selectedCharacter;

        return defaultCharacter;
    }

    void ApplyCharacterData(GameObject player, CharacterData data)
    {
        Health health = player.GetComponentInChildren<Health>();
        if (health)
            health.SetMaxHealth(Mathf.Max(60, data.health * 2));

        PlayerController controller = player.GetComponentInChildren<PlayerController>();
        if (controller)
            controller.speed = Mathf.Lerp(4.5f, 9.5f, data.speed / 100f);

        Gun gun = player.GetComponentInChildren<Gun>();
        if (gun)
        {
            gun.damage = Mathf.RoundToInt(Mathf.Lerp(12f, 48f, data.attack / 100f));

            if (data.weapon)
            {
                gun.damage = Mathf.RoundToInt(Mathf.Lerp(12f, 52f, data.weapon.damage / 100f));
                gun.autoAimAngle = Mathf.Lerp(12f, 30f, data.weapon.accuracy / 100f);
                gun.autoAimRadius = Mathf.Lerp(12f, 28f, data.weapon.accuracy / 100f);
            }
        }

        LegendaryGun legendaryGun = player.GetComponentInChildren<LegendaryGun>();
        if (legendaryGun)
        {
            legendaryGun.damage = Mathf.RoundToInt(Mathf.Lerp(24f, 80f, data.attack / 100f));

            if (data.weapon)
            {
                legendaryGun.damage = Mathf.RoundToInt(Mathf.Lerp(24f, 85f, data.weapon.damage / 100f));
                legendaryGun.reloadTime = Mathf.Lerp(1.8f, 0.45f, data.weapon.reloadSpeed / 100f);
                legendaryGun.autoAimAngle = Mathf.Lerp(14f, 34f, data.weapon.accuracy / 100f);
                legendaryGun.autoAimRadius = Mathf.Lerp(16f, 32f, data.weapon.accuracy / 100f);
            }
        }
    }
}
