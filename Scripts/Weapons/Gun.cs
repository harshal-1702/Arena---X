using UnityEngine;

public class Gun : MonoBehaviour
{
    public Camera cam;
    public int damage = 20;
    public float range = 100f;
    public bool autoAim = true;
    public float autoAimRadius = 20f;
    public float autoAimAngle = 25f;

    Animator anim;
    TeamMember owner;

    void Awake()
    {
        anim = GetComponent<Animator>();
        owner = GetComponentInParent<TeamMember>();

        if (!cam)
            cam = Camera.main;
    }

    public void Shoot()
    {
        if (!cam)
            cam = Camera.main;

        if (!cam)
            return;

        if (anim)
            anim.SetTrigger("Attack");

        RaycastHit hit;
        Ray ray = GetAimRay();

        if (Physics.Raycast(ray, out hit, range))
        {
            TeamMember targetTeam = hit.collider.GetComponentInParent<TeamMember>();
            if (owner && targetTeam && owner.team == targetTeam.team)
                return;

            CoverObject cover = hit.collider.GetComponentInParent<CoverObject>();
            if (cover)
            {
                cover.TakeDamage(damage);
                return;
            }

            HealthSystem hs = hit.collider.GetComponentInParent<HealthSystem>();
            if (hs != null && hs.transform.root != transform.root)
            {
                if (owner)
                    hs.TakeDamage(damage, owner.team);
                else
                    hs.TakeDamage(damage);
                return;
            }

            Health h = hit.collider.GetComponentInParent<Health>();
            if (h != null && h.transform.root != transform.root)
                h.TakeDamage(damage);
        }
    }

    Ray GetAimRay()
    {
        if (!autoAim)
            return cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        Transform target = FindAutoAimTarget();
        if (!target)
            return cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        Vector3 origin = cam.transform.position;
        Vector3 targetPoint = target.position + Vector3.up;
        return new Ray(origin, (targetPoint - origin).normalized);
    }

    Transform FindAutoAimTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, autoAimRadius);
        Transform bestTarget = null;
        float bestScore = float.MaxValue;

        foreach (Collider hit in hits)
        {
            Transform candidate = null;
            HealthSystem healthSystem = hit.GetComponentInParent<HealthSystem>();
            if (healthSystem && !healthSystem.IsDead)
                candidate = healthSystem.transform;

            Health health = hit.GetComponentInParent<Health>();
            if (!candidate && health && !health.IsDead)
                candidate = health.transform;

            if (!candidate || candidate.root == transform.root)
                continue;

            TeamMember targetTeam = candidate.GetComponent<TeamMember>();
            if (owner && targetTeam && owner.team == targetTeam.team)
                continue;

            Vector3 toTarget = candidate.position - cam.transform.position;
            float angle = Vector3.Angle(cam.transform.forward, toTarget);
            if (angle > autoAimAngle)
                continue;

            float score = toTarget.sqrMagnitude + angle * 4f;
            if (score < bestScore)
            {
                bestScore = score;
                bestTarget = candidate;
            }
        }

        return bestTarget;
    }
}
