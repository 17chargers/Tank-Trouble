using UnityEngine;

public class EnemyTurret : MonoBehaviour
{
    [Header("Inscribed")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float turnSpeed = 120f;
    public float fireCooldown = 1.5f;
    public float fireAngle = 5f;

    [Header("Dynamic")]
    public Transform target;
    public float nextFireTime = 0f;

    void Start() {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) target = player.transform;
    }

    void Update(){
        if (target == null) return;

        Vector3 direction = target.position -transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) return;

        Quaternion goal = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, turnSpeed * Time.deltaTime);

        bool aimed = Quaternion.Angle(transform.rotation, goal) < fireAngle;

        if (aimed && HasLineOfSight() && Time.time >= nextFireTime){
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            nextFireTime = Time.time + fireCooldown;
        }
    }

    bool HasLineOfSight() {
        Vector3 origin = firePoint.position;
        Vector3 toTarget = target.position - origin;
        toTarget.y = 0f;
        RaycastHit hit;

        if (Physics.Raycast(origin, toTarget.normalized, out hit, toTarget.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) {
            return hit.transform == target;
        }
        return false;
    }
}
