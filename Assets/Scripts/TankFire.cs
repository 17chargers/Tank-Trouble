using UnityEngine;

public class TankFire : MonoBehaviour
{
    [Header("Inscribed")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireCooldown = 0.4f;

    [Header("Dynamic")]
    public float nextFireTime = 0f;

    void Update() {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime) {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            SoundManager.S.Play(SoundManager.S.playerShot);
            nextFireTime = Time.time + fireCooldown;
        }
    }
}
