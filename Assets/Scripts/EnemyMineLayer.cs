using System.Collections.Generic;
using UnityEngine;

public class EnemyMineLayer : MonoBehaviour
{

    [Header("Inscribed")]
    public GameObject minePrefab;
    public float mineY = 0f;
    public float minDropTime = 5f;
    public float maxDropTime = 9f;
    public int maxMines = 3;
    public float triggerRadius = 2.5f;
    public float safeDistance = 3.5f;

    [Header("Dynamic")]
    public List<Mine> mines = new List<Mine>();
    public EnemyTurret turret;
    public Transform player;
    public float nextDropTime = 0f;

    void Start() {
        turret = GetComponentInChildren<EnemyTurret>();
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
        nextDropTime = Time.time + Random.Range(minDropTime, maxDropTime);
    }

    void Update(){
        mines.RemoveAll(m => m == null);

        if (Time.time >= nextDropTime && mines.Count < maxMines){
            Vector3 position = transform.position;
            position.y = mineY;
            GameObject dropped = Instantiate(minePrefab, position, Quaternion.identity);
            mines.Add(dropped.GetComponent<Mine>());
            nextDropTime = Time.time + Random.Range(minDropTime, maxDropTime);
        }

        turret.overrideTarget = FindMineToShoot();
    }

    Transform FindMineToShoot() {
        if (player == null) return null;

        foreach (Mine mine in mines) {
            float playerDistance = Vector3.Distance(Flat(mine.transform.position), Flat(player.position));
            float selfDistance = Vector3.Distance(Flat(mine.transform.position), Flat(transform.position));

            if (playerDistance < triggerRadius && selfDistance > safeDistance) {
                return mine.transform;
            }
        }
        return null;
    }

    Vector3 Flat(Vector3 v) {
        return new Vector3(v.x, 0f, v.z);
    }

}
