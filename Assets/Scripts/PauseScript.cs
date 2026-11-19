using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseScript : MonoBehaviour{

    public GameObject Panel;
    private Keyboard keyboard;
    private bool isPaused;

    void Start()
    {
        Panel.SetActive(false);
    }

    void Update()
    {
        keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame)
            return;

        if (isPaused)
            Continue();
        else
            Pause();
    }

    public void Pause(){
        Panel.SetActive(true);
        Time.timeScale = 0;
        isPaused = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Continue(){
        Panel.SetActive(false);
        Time.timeScale = 1;
        isPaused = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void LeaderBoards(){
        Time.timeScale = 1;
        SceneManager.LoadScene("LeaderBoards");
    }

    public void Quit(){
        Application.Quit();
    }
}
