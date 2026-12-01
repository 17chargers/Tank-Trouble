using UnityEngine;

public class Explosion : MonoBehaviour
{
    [Header("Inscribed")]
    public float duration = 0.4f;
    public float maxRadius = 3f;

    [Header("Dynamic")]
    public float timeAlive = 0f;
    public Renderer rend;
    public Color startColor;

    void Start() {
        rend = GetComponent<Renderer>();
        startColor = rend.material.color;
        transform.localScale = Vector3.zero;
    }

    void Update(){
        timeAlive += Time.deltaTime;
        float t = timeAlive / duration;

        if (t >= 1f) {
            Destroy(gameObject);
            return;
        }

        float radius = maxRadius * t;
        transform.localScale = Vector3.one * radius * 2f;

        Color c = startColor;
        c.a = startColor.a * (1f - t);
        rend.material.color = c;

        Collider[] hits = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider hit in hits) {
            TankHealth tank = hit.GetComponentInParent<TankHealth>();
            if (tank != null) tank.Die();

            Mine mine = hit.GetComponentInParent<Mine>();
            if (mine != null) mine.Explode();
        }
    }
}
