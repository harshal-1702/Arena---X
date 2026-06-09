using System.Collections.Generic;
using UnityEngine;

public class TeamManager : MonoBehaviour
{
    public static TeamManager Instance;

    public List<GameObject> red = new();
    public List<GameObject> blue = new();

    void Awake() => Instance = this;

    public void Register(GameObject obj, Team t)
    {
        if (!obj)
            return;

        if (t == Team.Red)
        {
            if (!red.Contains(obj))
                red.Add(obj);
        }
        else
        {
            if (!blue.Contains(obj))
                blue.Add(obj);
        }
    }

    public void Unregister(GameObject obj)
    {
        if (!obj)
            return;

        red.Remove(obj);
        blue.Remove(obj);
    }

    public List<GameObject> GetEnemies(Team t)
    {
        red.RemoveAll(item => item == null);
        blue.RemoveAll(item => item == null);
        return t == Team.Red ? blue : red;
    }

    public List<GameObject> GetAllies(Team t)
    {
        red.RemoveAll(item => item == null);
        blue.RemoveAll(item => item == null);
        return t == Team.Red ? red : blue;
    }
}
