using Unity.VectorGraphics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Pause_Manager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu, deathMenu;
    private bool isAlive = true;

    void Start()
    {
        
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape) && isAlive)
        {
            // stop?.Invoke();
            Time.timeScale = 0f;
            Cursor.visible = true;
            pauseMenu.SetActive(true);
        }
    }
    public void DeathTrigger()
    {
        Time.timeScale = 0f;
        isAlive = false;
        Cursor.visible = true;
        deathMenu.SetActive(true);
    }

    public void WinTrigger()
    {
        Cursor.visible = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Unpause()
    {
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Quit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Start");
    }
}
