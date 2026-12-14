using UnityEngine;
using System.Collections.Generic;

public class Bullet : MonoBehaviour
{
   [Header("Inscribed")]
   public float speed = 10f;
   public int maxBounces = 1;
   public float radius = 0.12f;

   [Header("Dynamic")]
   public Vector3 direction;
   public int bounceCount = 0;
   public List<TankHealth> ignoredTanks = new List<TankHealth>();
   public int hitMask;

   void Start() {

    hitMask = Physics.DefaultRaycastLayers & ~(1 << LayerMask.NameToLayer("Pit"));

    direction = transform.forward;

    foreach (Collider c in Physics.OverlapSphere(transform.position, radius)){
        TankHealth t = c.GetComponentInParent<TankHealth>();
        if(t != null && !ignoredTanks.Contains(t)) ignoredTanks.Add(t);
    }
   }

   void FixedUpdate(){

    foreach (Collider c in Physics.OverlapSphere(transform.position, radius)){
        TankHealth t = c.GetComponentInParent<TankHealth>();
        if (t != null && !ignoredTanks.Contains(t)){
            t.Die();
            Destroy(gameObject);
            return;
        }
    }

    float distance = speed * Time.fixedDeltaTime;
    RaycastHit hit;

    if (Physics.SphereCast(transform.position, radius, direction, out hit, distance, hitMask)) {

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
        SoundManager.S.Play(SoundManager.S.ricochet, 0.7f);
    } else {
        transform.position += direction * distance;
    }
   }
}
