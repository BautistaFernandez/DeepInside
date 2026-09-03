using UnityEngine;

public class EndGame : MonoBehaviour
{
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego.");
    }
}
