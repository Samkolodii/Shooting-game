using UnityEngine;

public class Leaderboard : MonoBehaviour{
    private GUIStyle style = new GUIStyle(GUI.skin.label);

    public static void AddScore(int newScore){
        int[] scores = new int[10];

        for (int i = 0; i < 10; i++){
            scores[i] = PlayerPrefs.GetInt("score" + i, 0);
        }

        int smallest = 0;
        for (int i = 1; i < 10; i++){
            if (scores[i] < scores[smallest])
            {
                smallest = i;
            }
        }

        if (newScore > scores[smallest]){
            scores[smallest] = newScore;
        }

        for (int i = 0; i < 10; i++){
            for (int j = i + 1; j < 10; j++)
            {
                if (scores[j] > scores[i])
                {
                    int temp = scores[i];
                    scores[i] = scores[j];
                    scores[j] = temp;
                }
            }
        }

        for (int i = 0; i < 10; i++){
            PlayerPrefs.SetInt("score" + i, scores[i]);
        }

        PlayerPrefs.Save();
    }

    void OnGUI(){

        if (style == null)
            style = new GUIStyle(GUI.skin.label);

        style.fontSize = 36;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = new Color(1f, 1f, 1f);

        GUI.Label(new Rect(Screen.width /2 - 150, 20, 300, 40), "Top 10", style);

        for (int i = 0; i < 10; i++)
        {
            int score = PlayerPrefs.GetInt("score" + i, 0);
            GUI.Label(new Rect(Screen.width /2 - 150 , 70 + i * 30, 300, 30), (i + 1) + ".  " + score, style );
        }
    }
}
