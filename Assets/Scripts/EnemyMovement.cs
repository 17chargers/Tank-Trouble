using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Inscribed")]
    public float moveSpeed = 2f;
    public float turnSpeed = 100f;
    public float wallCheckDistance = 1.2f;
    public float checkRadius = 0.4f;
    public float checkHeight = 0.5f;
    public float minDirectionTime = 1.5f;
    public float maxDirectionTime = 4f;
    public float moveAngle = 20f;
    public float mineCheckDistance = 2.5f;
    public bool allowDiagonals = true;

    [Header("Dynamic")]
    public Rigidbody rb;
    public Vector3 moveDirection;
    public float nextChangeTime = 0f;

    void Awake() {
        rb = GetComponent<Rigidbody>();
    }

    void Start() {
        PickDirection();
    }

    void PickDirection() {
        Vector3[] straight = {Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
        Vector3[] diagonal = {new Vector3(1f, 0f, 1f).normalized,new Vector3(-1f, 0f, 1f).normalized,new Vector3(1f, 0f, -1f).normalized,new Vector3(-1f, 0f, -1f).normalized};

        int count = allowDiagonals ? 8 : 4;

        for (int i = 0; i < 12; i++){
            int index = Random.Range(0,count);
            Vector3 canidate = index < 4 ? straight[index] : diagonal[index - 4];

            if (!PathBlocked(canidate)){
                moveDirection = canidate;
                break;
            }
        }

        nextChangeTime = Time.time + Random.Range(minDirectionTime, maxDirectionTime);
    }

    bool PathBlocked(Vector3 direction) {
        Vector3 origin = transform.position;
        origin.y = checkHeight;

        if (Physics.SphereCast(origin, checkRadius, direction, out RaycastHit wallHit, wallCheckDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)){
            return true;
        } 

        RaycastHit[] hits = Physics.SphereCastAll(origin, checkRadius, direction, mineCheckDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
        foreach (RaycastHit h in hits){
            if (h.distance <= 0f) continue;
            if (h.collider.GetComponentInParent<Mine>() != null) return true;
        }
        return false;

    }

    void FixedUpdate(){
        if (Time.time >= nextChangeTime || PathBlocked(moveDirection)){
            PickDirection();
        }

        Quaternion target = Quaternion.LookRotation(moveDirection);
        rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, target, turnSpeed * Time.fixedDeltaTime));

        float angle = Quaternion.Angle(rb.rotation, target);
        rb.velocity = (angle < moveAngle && !PathBlocked(moveDirection)) ? moveDirection * moveSpeed : Vector3.zero;

    }

}
