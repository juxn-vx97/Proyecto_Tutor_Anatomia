using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorEscenas : MonoBehaviour
{
    // Método para ir a la escena del corazón
    public void CargarEscenaAR()
    {
        SceneManager.LoadScene("Escena_AR");
    }

    // Método para regresar al Menú Principal
    public void CargarMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}
