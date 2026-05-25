using UnityEngine;
using UnityEngine.SceneManagement;
public class Bottoni_Menu : MonoBehaviour
{
    public void Avvia()
    {
        SceneManager.LoadScene("Scena_Fiume");
    }

    public void Esci()
    {
        Application.Quit();
        Debug.Log("Gioco chiuso");
    }

    public void Opzioni()
    {
        SceneManager.LoadScene("Scena_Opzioni");
    }

}
