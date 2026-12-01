using UnityEngine;

public class StealthTank : MonoBehaviour
{
    [Header("Inscribed")]
    public float visibleTime = 4f;
    public float invisibleTime = 3f;
    public float flickerTime = 0.6f;
    public float flickerRate = 0.1f;

    [Header("Dynamic")]
    public Renderer[] renderers;
    public bool invisible = false;
    public float phaseEndTime = 0f;

    void Start() {
        renderers = GetComponentsInChildren<Renderer>();
        phaseEndTime = Time.time + visibleTime;
    }

    void Update() {

        if (Time.time >= phaseEndTime) {
        
            invisible = !invisible;
            phaseEndTime = Time.time + (invisible ? invisibleTime : visibleTime);
            SetVisible(!invisible);
        
        } else if (invisible && phaseEndTime - Time.time < flickerTime) {
            
            bool on = Mathf.FloorToInt(Time.time / flickerRate) % 2 == 0;
            SetVisible(on);
        }
    }

    void SetVisible(bool visible) {
        foreach (Renderer r in renderers) {
            r.enabled = visible;
        }
    }

}
