using System.Collections;
using UnityEngine;

public class ShadowAbility : MonoBehaviour
{
    public Renderer model;
    public float duration = 3f;

    Coroutine stealthRoutine;

    void Awake()
    {
        if (!model)
            model = GetComponentInChildren<Renderer>();
    }

    public void Use()
    {
        if (!model)
            return;

        if (stealthRoutine != null)
            StopCoroutine(stealthRoutine);

        stealthRoutine = StartCoroutine(Stealth());
    }

    IEnumerator Stealth()
    {
        model.enabled = false;
        yield return new WaitForSeconds(duration);

        if (model)
            model.enabled = true;

        stealthRoutine = null;
    }
}
