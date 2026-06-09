using UnityEngine;

public class CapturePoint : MonoBehaviour
{
    public float captureTime = 5f;

    float redTime;
    float blueTime;
    float scoreTimer;

    public Team owner;

    void Update()
    {
        scoreTimer += Time.deltaTime;

        if (scoreTimer >= 3f)
        {
            if (owner == Team.Red || owner == Team.Blue)
                FindObjectOfType<GameScore>()?.AddScore(owner);

            scoreTimer = 0f;
        }
    }

    void OnTriggerStay(Collider other)
    {
        TeamMember tm = other.GetComponent<TeamMember>();
        if (tm == null)
            tm = other.GetComponentInParent<TeamMember>();

        if (tm == null)
            return;

        if (tm.team == Team.Red)
        {
            redTime += Time.deltaTime;
            blueTime = 0f;
        }
        else
        {
            blueTime += Time.deltaTime;
            redTime = 0f;
        }

        if (redTime >= captureTime)
            SetOwner(Team.Red);

        if (blueTime >= captureTime)
            SetOwner(Team.Blue);
    }

    void SetOwner(Team t)
    {
        owner = t;
        redTime = 0f;
        blueTime = 0f;
        Debug.Log("Captured by " + t);
    }
}
