using UnityEngine;
using UnityEngine.SceneManagement;
public class Bottoni_Menu : MonoBehaviour
{
    public void Avvia()
    {
        SceneManager.LoadScene("Potenziamenti");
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
