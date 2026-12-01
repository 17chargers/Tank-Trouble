using UnityEngine;

public class EnemyTurret : MonoBehaviour
{
    [Header("Inscribed")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float turnSpeed = 120f;
    public float fireCooldown = 1.5f;
    public float fireAngle = 5f;
    public float spreadAngle = 0f;
    public int burstSize = 0;
    public float burstPause = 2f;

    [Header("Dynamic")]
    public Transform target;
    public Transform overrideTarget;
    public float nextFireTime = 0f;
    public int shotsInBurst = 0;
    public int hitMask;

    void Start() {
        hitMask = Physics.DefaultRaycastLayers & ~(1 << LayerMask.NameToLayer("Pit"));
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) target = player.transform;
    }

    void Update(){

        Transform aimAt = overrideTarget != null ? overrideTarget : target;
        if (aimAt == null) return;

        Vector3 direction = aimAt.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) return;

        Quaternion goal = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, turnSpeed * Time.deltaTime);

        bool aimed = Quaternion.Angle(transform.rotation, goal) < fireAngle;

        if (aimed && HasLineOfSight(aimAt) && Time.time >= nextFireTime){
            float spread = Random.Range(-spreadAngle, spreadAngle);
            Quaternion rotation = firePoint.rotation * Quaternion.Euler(0f, spread, 0f);
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            SoundManager.S.Play(SoundManager.S.enemyShot, 0.6f);

            shotsInBurst++;
            if (burstSize > 0 && shotsInBurst >= burstSize) {
                shotsInBurst = 0;
                nextFireTime = Time.time + burstPause;
            } else{
                nextFireTime = Time.time + fireCooldown;
            }
            
        }
    }

    bool HasLineOfSight(Transform aimAt) {
        Vector3 origin = firePoint.position;
        Vector3 toTarget = aimAt.position - origin;
        toTarget.y = 0f;
        RaycastHit hit;

        if (Physics.Raycast(origin, toTarget.normalized, out hit, toTarget.magnitude, hitMask, QueryTriggerInteraction.Ignore)) {
            return hit.transform == aimAt;
        }
        return aimAt == overrideTarget;
    }
}
