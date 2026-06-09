using UnityEngine;

public class ArenaManager : MonoBehaviour
{
    public enum ArenaType { Inferno, Ice, Storm, Void }

    public ArenaType currentArena;

    public GameObject lava;
    public ParticleSystem snow;
    public GameObject lightning;
    public GameObject zeroGravity;

    BattleManager battleManager;
    bool arenaStarted;

    void Start()
    {
        battleManager = FindObjectOfType<BattleManager>();
        ResetArena();

        if (!battleManager || battleManager.BattleStarted)
            StartArena();
    }

    void Update()
    {
        if (!arenaStarted && battleManager && battleManager.BattleStarted)
            StartArena();
    }

    public void StartArena()
    {
        if (arenaStarted)
            return;

        arenaStarted = true;
        Setup();
    }

    void ResetArena()
    {
        CancelInvoke();

        if (snow)
            snow.Stop();
        if (lightning)
            lightning.SetActive(false);
        if (zeroGravity)
            zeroGravity.SetActive(false);
    }

    void Setup()
    {
        switch (currentArena)
        {
            case ArenaType.Inferno:
                InvokeRepeating(nameof(RiseLava), 3f, 3f);
                break;

            case ArenaType.Ice:
                if (snow)
                    snow.Play();
                break;

            case ArenaType.Storm:
                if (lightning)
                    lightning.SetActive(true);
                InvokeRepeating(nameof(LightningStrike), 2f, 2f);
                break;

            case ArenaType.Void:
                if (zeroGravity)
                    zeroGravity.SetActive(true);
                break;
        }
    }

    void RiseLava()
    {
        if (lava)
            lava.transform.position += Vector3.up * 0.3f;
    }

    void LightningStrike()
    {
        Debug.Log("Lightning Strike");
    }
}
