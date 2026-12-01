using UnityEngine;

public class Bullet : MonoBehaviour
{
   [Header("Inscribed")]
   public float speed = 10f;
   public int maxBounces = 1;
   public float radius = 0.12f;

   [Header("Dynamic")]
   public Vector3 direction;
   public int bounceCount = 0;

   void Start() {
    direction = transform.forward;
   }

   void FixedUpdate(){
    float distance = speed * Time.fixedDeltaTime;
    RaycastHit hit;

    if (Physics.SphereCast(transform.position, radius, direction, out hit, distance)) {

        TankHealth tank = hit.collider.GetComponentInParent<TankHealth>();
        if (tank != null){
            tank.Die();
            Destroy(gameObject);
            return;
        }

        Mine mine = hit.collider.GetComponentInParent<Mine>();
        if (mine != null) {
            mine.Explode();
            Destroy(gameObject);
            return;
        }

        Bullet otherBullet = hit.collider.GetComponentInParent<Bullet>();
        if (otherBullet != null) {
            Destroy(otherBullet.gameObject);
            Destroy(gameObject);
            return;
        }

        if (bounceCount >= maxBounces) {
            Destroy(gameObject);
            return;
        }

        transform.position += direction * hit.distance;
        direction = Vector3.Reflect(direction, hit.normal);
        direction.y = 0f;
        direction.Normalize();
        transform.rotation = Quaternion.LookRotation(direction);
        transform.position += direction * (distance - hit.distance);
        bounceCount++;
    } else {
        transform.position += direction * distance;
    }
   }
}
