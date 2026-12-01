using UnityEngine;

public class TankHealth : MonoBehaviour
{
    [Header("Dynamic")]
    public bool isDead = false;

    void Start() {
        if (!CompareTag("Player")) GameManager.S.enemiesAlive++;
    }

    public void Die() {
        if (isDead) return;
        isDead = true;
        GameManager.S.TankDied(CompareTag("Player"));
        SoundManager.S.Play(SoundManager.S.tankDestroyed);
        Destroy(gameObject);
    }
}
