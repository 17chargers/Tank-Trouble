using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    static public GameManager S;

    [Header("Inscribed")]
    public KeyCode restartKey = KeyCode.R;
    public int fontSize = 40;

    [Header("Dynamic")]
    public int enemiesAlive = 0;
    public bool gameOver = false;
    public bool won = false;

    void Awake() {
        S = this;
    }

    public void TankDied(bool wasPlayer) {
         if(gameOver) return;

         if (wasPlayer) {
            gameOver = true;
            won = false;
         } else {
            enemiesAlive--;
            if (enemiesAlive <= 0) {
                gameOver = true;
                won = true;
            }
         }
    }

    void Update() {
        if (gameOver && Input.GetKeyDown(restartKey)){
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void OnGUI() {
        if(!gameOver) return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = fontSize;
        style.alignment = TextAnchor.MiddleCenter;

        string message = won ? "You Win!" : "You Died";
        Rect area = new Rect(0, Screen.height / 2 - 80, Screen.width, 160);
        GUI.Label(area, message + "\nPress R to restart", style);
    }
}
