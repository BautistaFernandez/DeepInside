using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControls : MonoBehaviour
{
    [SerializeField] private string startSceneName = "MainMenu";

    public void RestartGame()
    {
        Time.timeScale = 1f;

        // Liberar el cursor para que funcionen los botones del menú destino.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(startSceneName);
    }

    public void RestartCurrentScene()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego.");
    }
}
