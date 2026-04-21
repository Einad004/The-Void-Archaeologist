using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para el botón de reintentar

public class GameUIManager : MonoBehaviour
{
    [SerializeField] private GameObject deathPanel; 

    public void ShowDeathScreen()
    {
        if (deathPanel != null)
        {
            deathPanel.SetActive(true);
            Time.timeScale = 0f; // Congela el movimiento de todo el juego
            Cursor.visible = true; // Hace que el mouse se vea
            Cursor.lockState = CursorLockMode.None; // Libera el mouse para poder hacer clic
        }
    }

    // Esta función la conectaremos al botón "REINTENTAR"
    public void RetryGame()
    {
        Time.timeScale = 1f; // Devuelve el tiempo a la normalidad
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}