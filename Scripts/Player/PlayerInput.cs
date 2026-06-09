using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public Gun gun;
    public LegendaryGun legendaryGun;

    public TeleportAbility teleport;
    public HealAbility heal;
    public ShadowAbility shadow;
    public SpeedAbility speed;
    public LegendaryAbility ultimate;

    public Health health;

    BattleManager battleManager;

    void Awake()
    {
        if (!gun)
            gun = GetComponentInChildren<Gun>();

        if (!legendaryGun)
            legendaryGun = GetComponentInChildren<LegendaryGun>();

        if (!teleport)
            teleport = GetComponent<TeleportAbility>();
        if (!teleport)
            teleport = GetComponentInChildren<TeleportAbility>();

        if (!heal)
            heal = GetComponent<HealAbility>();
        if (!heal)
            heal = GetComponentInChildren<HealAbility>();

        if (!shadow)
            shadow = GetComponent<ShadowAbility>();
        if (!shadow)
            shadow = GetComponentInChildren<ShadowAbility>();

        if (!speed)
            speed = GetComponent<SpeedAbility>();
        if (!speed)
            speed = GetComponentInChildren<SpeedAbility>();

        if (!ultimate)
            ultimate = GetComponent<LegendaryAbility>();
        if (!ultimate)
            ultimate = GetComponentInChildren<LegendaryAbility>();

        if (!health)
            health = GetComponent<Health>();
        if (!health)
            health = GetComponentInChildren<Health>();
    }

    void Start()
    {
        battleManager = FindObjectOfType<BattleManager>();
    }

    void Update()
    {
        if (battleManager && !battleManager.BattleStarted)
            return;

        if (gun && Input.GetMouseButtonDown(0))
            gun.Shoot();
        if (legendaryGun && Input.GetMouseButtonDown(1))
            legendaryGun.Shoot();

        if (teleport && Input.GetKeyDown(KeyCode.T))
            teleport.Use();
        if (heal && Input.GetKeyDown(KeyCode.H))
            heal.Use(health);

        if (shadow && Input.GetKeyDown(KeyCode.Alpha1))
            shadow.Use();
        if (speed && Input.GetKeyDown(KeyCode.Alpha2))
            speed.Use();

        if (ultimate && Input.GetKeyDown(KeyCode.Q))
            ultimate.Use();
    }
}
