using UnityEngine;

public class Mine : MonoBehaviour
{
    [Header("Inscribed")]
    public float  armDelay = 2f;
    public float explosionRadius = 3f;
    public GameObject explosionPrefab;

    [Header("Dynamic")]
    public bool armed = false;
    public bool exploded = false;

    void Start() {
        Invoke("Arm", armDelay);
    }

    void Arm() {
        armed = true;
    }

    void OnTriggerStay(Collider other) {
         if(!armed || exploded ) return;
         if (other.GetComponentInParent<TankHealth>() != null) Explode();
    }

    public void Explode() {
        if (exploded) return;
        exploded = true;

        GameObject effect = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        effect.GetComponent<Explosion>().maxRadius = explosionRadius;

        Destroy(gameObject);
    }
}
