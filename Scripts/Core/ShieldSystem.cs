using System.Collections;
using UnityEngine;

public class ShieldSystem : MonoBehaviour
{
    public int maxShield = 20000;

    int currentShield;
    Coroutine rechargeRoutine;

    void Start()
    {
        currentShield = maxShield;
    }

    public bool AbsorbDamage(int dmg)
    {
        if (currentShield <= 0)
            return false;

        currentShield -= dmg;

        if (rechargeRoutine != null)
            StopCoroutine(rechargeRoutine);

        rechargeRoutine = StartCoroutine(Recharge());
        return true;
    }

    IEnumerator Recharge()
    {
        yield return new WaitForSeconds(3f);
        currentShield = maxShield;
        rechargeRoutine = null;
    }
}
