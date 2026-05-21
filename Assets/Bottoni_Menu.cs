using UnityEngine;
using UnityEngine.SceneManagement;
public class Bottoni_Menu : MonoBehaviour
{
    public void Avvia(){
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
