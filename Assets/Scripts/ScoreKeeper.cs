using UnityEngine;

public class ScoreKeeper : MonoBehaviour{

    private GUIStyle style;

    static public int playerScore;
    static public int npcScore;
    static bool scoreSaved;

    public float timeLeft = 300f;

    void Awake()
    {
        playerScore = 0;
        npcScore = 0;
        scoreSaved = false;
    }

    void Update()
    {
        if (timeLeft <= 0f)
            return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            Time.timeScale = 0f;
            SaveScore();
        }
    }

    void OnApplicationQuit()
    {
        SaveScore();
    }

    void SaveScore()
    {
        if (scoreSaved)
            return;

        scoreSaved = true;
        Leaderboard.AddScore(playerScore);
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = 36;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.white;
        }

        GUI.Label(new Rect(20, 20, 500, 60), "You: " + playerScore + "   NPC: " + npcScore, style);

        int minutes = (int)(timeLeft / 60f);
        int seconds = (int)(timeLeft % 60f);
        GUI.Label(new Rect(Screen.width / 2f - 60f, 20, 200, 60), minutes + ":" + seconds.ToString("00"), style);

        if (timeLeft <= 0f)
        {
            string result = playerScore > npcScore ? "You win!" : playerScore < npcScore ? "NPC wins!" : "It's a tie!";
            GUI.Label(new Rect(Screen.width / 2f - 150f, Screen.height / 2f - 30f, 400, 60), "Time's up! " + result, style);
        }
    }
}
