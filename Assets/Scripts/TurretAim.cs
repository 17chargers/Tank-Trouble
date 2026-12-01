using UnityEngine;

public class TurretAim : MonoBehaviour
{
    [Header("Dynamic")]
    public Camera cam;

    void Start() {
        cam = Camera.main;
    }

    void LateUpdate(){
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane aimPlane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));

        if (aimPlane.Raycast(ray, out float distance)) {
            Vector3 point = ray.GetPoint(distance);
            Vector3 direction = point - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f) {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }
    }
}
