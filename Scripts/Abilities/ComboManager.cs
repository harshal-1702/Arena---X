using System.Collections.Generic;
using UnityEngine;

public class ComboManager : MonoBehaviour
{
    List<string> combo = new();
    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 3f)
            combo.Clear();
    }

    public void Add(string ability)
    {
        combo.Add(ability);
        timer = 0;
        Check();
    }

    void Check()
    {
        string seq = string.Join("-", combo);

        if (seq.Contains("Fire-Ice"))
            Debug.Log("Steam Explosion");

        if (seq.Contains("Ice-Laser"))
            Debug.Log("Freeze Beam");
    }
}
