using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    static public GameManager S;

    [Header("Inscribed")]
    public GameObject[] levelPrefabs;
    public KeyCode restartKey = KeyCode.R;
    public int fontSize = 40;

    [Header("Dynamic")]
    public int levelIndex = 0;
    public GameObject currentLevel;
    public int enemiesAlive = 0;
    public bool gameOver = false;
    public bool won = false;

    void Awake() {
        S = this;
    }

    void Start(){
        LoadLevel(levelIndex);
    }

    void LoadLevel(int index) {
        if (currentLevel != null){
            currentLevel.SetActive(false);
            Destroy(currentLevel); 
        } 
        ClearLeftovers();

        enemiesAlive = 0;
        gameOver = false;
        won = false;
        levelIndex = index;

        currentLevel = Instantiate(levelPrefabs[levelIndex]);
    }

    void ClearLeftovers(){
        foreach(Bullet b in FindObjectsOfType<Bullet>()) Destroy(b.gameObject);
        foreach(Mine m in FindObjectsOfType<Mine>()) Destroy(m.gameObject);
        foreach(Explosion e in FindObjectsOfType<Explosion>()) Destroy(e.gameObject);
    }

    public void TankDied(bool wasPlayer) {
         if(gameOver) return;

         if (wasPlayer) {
            gameOver = true;
            won = false;
            SoundManager.S.Play(SoundManager.S.loseJingle, 0.2f);
         } else {
            enemiesAlive--;
            if (enemiesAlive <= 0) {
                gameOver = true;
                won = true;
                SoundManager.S.Play(SoundManager.S.winJingle);
            }
         }
    }

    void Update() {
        if (gameOver && Input.GetKeyDown(restartKey)){
            int next = won ? levelIndex + 1 : levelIndex;
            if(next >= levelPrefabs.Length) next = 0;
            LoadLevel(next);
        }
    }

    void OnGUI() {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(new Rect(0,0,Screen.width, 40), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(0, Screen.height - 36, Screen.width, 36), Texture2D.whiteTexture);
        GUI.color = Color.white;

        style.fontSize = 24;
        GUI.Label(new Rect(15, 5, 300, 34), "Level " + (levelIndex + 1), style);

        style.fontSize = 18;
        GUI.Label(new Rect(15, Screen.height - 33, Screen.width - 30, 30), "WASD: Move   Mouse: Aim   Click: Fire   Space: Drop Mine ", style);
        

        if(!gameOver) return;

        style.fontSize = fontSize;
        style.alignment = TextAnchor.MiddleCenter;

        string message;
        if (!won) message = "You Died\nPress R to retry";
        else if (levelIndex >= levelPrefabs.Length - 1) message = "All Levels Cleared!\nPress R to play again!";
        else message = "Level Cleared!\nPress R for the next level";

        Rect area = new Rect(0, Screen.height / 2 - 80, Screen.width, 160);
        GUI.Label(area, message, style);
    }
}
