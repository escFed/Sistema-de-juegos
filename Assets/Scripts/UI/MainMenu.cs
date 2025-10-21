using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Debug.Log("Quit!");

#if UNITY_EDITOR
        
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
        // WebGL no puede cerrar la pestaña. Mostrá un panel "Pulsa ESC/cerra la pestaña".
        // (Opcional: activar un overlay propio aquí)
#else
        // Builds de escritorio / Android
        Application.Quit();
#endif
    }
}


