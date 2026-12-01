using UnityEngine;

public class MineLayer : MonoBehaviour
{
    [Header("Inscribed")]
    public GameObject minePrefab;
    public KeyCode dropKey = KeyCode.Space;
    public float dropDistance = 1.1f;
    public float mineY = 0f;
    public float dropCooldown = 2f;

    [Header("Dynamic")]
    public float nextDropTime = 0f;

    void Update() {

        if (!CompareTag("Player")) return;

        if (Input.GetKeyDown(dropKey) && Time.time >= nextDropTime) {
            Vector3 position = transform.position - transform.forward * dropDistance;
            position.y = mineY;
            Instantiate(minePrefab, position, Quaternion.identity);
            nextDropTime = Time.time + dropCooldown;
        }
    }
}
