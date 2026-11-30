using UnityEngine;
using UnityEngine.SceneManagement;


public class PauseController : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject pauseBtn;

    public void PauseBtn()
    {
        MostrarPausa(true);
    }

    public void ResumeBtn()
    {
        MostrarPausa(false);
    }

    private void MostrarPausa(bool enPausa)
    {
        Time.timeScale = enPausa ? 0f : 1f;
        pauseBtn.SetActive(!enPausa);
        pauseMenu.SetActive(enPausa);
    }

    public void RestartBtn()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
    }

    public void GoToMenuBtn()
    {
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1;
    }

    public void ExitBtn()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif  
    }
}
