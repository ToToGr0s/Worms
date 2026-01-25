using UnityEngine;

public abstract class Weapon_Tuto : MonoBehaviour
{
    [SerializeField] protected GameObject bulletPrefab;
    [SerializeField] protected Transform firePoint;
    [SerializeField] protected LineRenderer trajectoryLine;
    [SerializeField] protected GameObject FlashPrefab;
    [SerializeField] protected int trajectoryPoints = 50;
    [SerializeField] protected float trajectoryMaxDist = 100f;
    [SerializeField] protected float minShootForce = 5f;
    [SerializeField] protected float maxShootForce = 20f;
    [SerializeField] protected float gravity = -9.81f;
    [SerializeField] public float currentForce = 10f;

    protected LayerMask hitMask;

    protected virtual void Awake()
    {
        hitMask = LayerMask.GetMask("Default", "Ground", "Environment", "Player");
        if (trajectoryLine == null) trajectoryLine = GetComponent<LineRenderer>();
        trajectoryLine.enabled = true;
        trajectoryLine.positionCount = trajectoryPoints;
        trajectoryLine.useWorldSpace = true;
    }

    public abstract void Shoot();
    public abstract string WeaponName { get; }

    public virtual void UpdateTrajectory()
    {
        Vector3 startPos = firePoint.position;
        Vector3 startVel = firePoint.forward * currentForce;
        Vector3[] points = new Vector3[trajectoryPoints];
        int pointCount = 0;

        for (float time = 0; time < trajectoryMaxDist / currentForce; time += Time.fixedDeltaTime)
        {
            if (pointCount >= trajectoryPoints) break;
            Vector3 point = CalculateTrajectoryPoint(startPos, startVel, time);
            points[pointCount] = point;
            pointCount++;
            if (Physics.Raycast(startPos, point - startPos, out RaycastHit hit, (point - startPos).magnitude, hitMask))
            {
                points[pointCount - 1] = hit.point;
                break;
            }
        }
        trajectoryLine.positionCount = pointCount;
        trajectoryLine.SetPositions(points);
    }

    protected virtual Vector3 CalculateTrajectoryPoint(Vector3 startPos, Vector3 startVel, float time)
    {
        Vector3 theoreticalPos = startPos + startVel * time + 0.5f * new Vector3(0, gravity, 0) * time * time;
        Vector3 direction = theoreticalPos - startPos;
        if (Physics.Raycast(startPos, direction.normalized, out RaycastHit hit, direction.magnitude, hitMask))
            return hit.point;
        return theoreticalPos;
    }

    public virtual void SetTrajectoryVisible(bool visible)
    {
        if (trajectoryLine != null)
        {
            trajectoryLine.enabled = visible;
        }
    }
    public virtual void AdjustForce(float delta)
    {
        currentForce = Mathf.Clamp(currentForce + delta, minShootForce, maxShootForce);
    }
}
