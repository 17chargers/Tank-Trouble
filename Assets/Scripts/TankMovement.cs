using UnityEngine;

public class TankMovement : MonoBehaviour
{
    [Header("Inscribed")]
    public float moveSpeed = 4f;
    public float turnSpeed = 360f;

    [Header("Dynamic")]
    private Rigidbody rb;
    private Vector3 moveInput;

    void Awake() {

        rb = GetComponent<Rigidbody>();
    }

    void Update() {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        moveInput = new Vector3(x, 0f, z).normalized;
    }

    void FixedUpdate(){
        rb.velocity = moveInput * moveSpeed;

        if (moveInput != Vector3.zero){
            Quaternion target = Quaternion.LookRotation(moveInput);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, target, turnSpeed * Time.fixedDeltaTime));
        }
    }
}
