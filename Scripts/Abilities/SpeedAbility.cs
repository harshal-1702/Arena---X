using System.Collections;
using UnityEngine;

public class SpeedAbility : MonoBehaviour
{
    public PlayerController player;
    public float multiplier = 2f;
    public float duration = 3f;

    Coroutine boostRoutine;

    void Awake()
    {
        if (!player)
            player = GetComponent<PlayerController>();

        if (!player)
            player = GetComponentInParent<PlayerController>();
    }

    public void Use()
    {
        if (!player)
            return;

        if (boostRoutine != null)
            StopCoroutine(boostRoutine);

        boostRoutine = StartCoroutine(Boost());
    }

    IEnumerator Boost()
    {
        float originalSpeed = player.speed;
        player.speed = originalSpeed * multiplier;
        yield return new WaitForSeconds(duration);
        player.speed = originalSpeed;
        boostRoutine = null;
    }
}
