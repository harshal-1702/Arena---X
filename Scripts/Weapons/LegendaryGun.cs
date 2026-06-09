using System.Collections;
using UnityEngine;

public class LegendaryGun : MonoBehaviour
{
    public Camera cam;
    public int damage = 35;
    public float range = 120f;
    public bool autoAim = true;
    public float autoAimRadius = 24f;
    public float autoAimAngle = 30f;

    public int maxAmmo = 30;
    public float reloadTime = 1f;

    int ammo;
    bool reloading;
    TeamMember owner;

    void Start()
    {
        if (!cam)
            cam = Camera.main;

        owner = GetComponentInParent<TeamMember>();
        ammo = maxAmmo;
    }

    public void Shoot()
    {
        if (!cam)
            cam = Camera.main;

        if (!cam)
            return;

        if (reloading)
            return;

        if (ammo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        ammo--;

        Vector3 dir = GetAimDirection() + Random.insideUnitSphere * 0.02f;
        Ray ray = new Ray(cam.transform.position, dir.normalized);

        RaycastHit hit;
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
            if (hs && hs.transform.root != transform.root)
            {
                if (owner)
                    hs.TakeDamage(damage, owner.team);
                else
                    hs.TakeDamage(damage);
                return;
            }

            Health h = hit.collider.GetComponentInParent<Health>();
            if (h && h.transform.root != transform.root)
                h.TakeDamage(damage);
        }
    }

    Vector3 GetAimDirection()
    {
        if (!autoAim)
            return cam.transform.forward;

        Transform target = FindAutoAimTarget();
        if (!target)
            return cam.transform.forward;

        Vector3 targetPoint = target.position + Vector3.up;
        return (targetPoint - cam.transform.position).normalized;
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

    IEnumerator Reload()
    {
        reloading = true;
        yield return new WaitForSeconds(reloadTime);
        ammo = maxAmmo;
        reloading = false;
    }
}
